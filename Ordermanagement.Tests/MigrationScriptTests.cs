using System.Runtime.CompilerServices;
using BabyShop.DatabaseMigration;
using BabyShop.Domain.Entities;
using BabyShop.Domain.Enums;
using BabyShop.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BabyShop.Tests;

public class MigrationScriptTests
{
    /// <summary>
    /// The scripts that are run by hand on the server, in their order, on a database with an order paid through the old Node server
    /// </summary>
    [Fact]
    public async Task The_scripts_bring_the_live_database_up_to_date()
    {
        var connectionString = await TestDatabase.Create("20261201000329_AddedSupplierIdInOrder");
        var order = TestOrders.Create();

        await using (var context = DbContextFactory.Create(connectionString))
        {
            context.Orders.Add(order);
            context.Payments.Add(Payment.Create(order.Id, PaymentProvider.Manual, PaymentMethod.Twint, 46.90m, "CHF", "payrexx:40308481"));
            await context.SaveChangesAsync();
        }

        var folder = Path.Combine(Path.GetDirectoryName(ThisFile())!, "../Ordermanagement.DatabaseMigration/Scripts");

        await using (var connection = new NpgsqlConnection(connectionString))
        {
            await connection.OpenAsync();

            // Running one twice does no harm
            foreach (var script in new[] { "AddPayrexxAndOrderEmails", "AddPayrexxAndOrderEmails", "AddStockAlerts", "AddStockAlerts" })
            {
                await using var command = new NpgsqlCommand(await File.ReadAllTextAsync(Path.Combine(folder, $"{script}.sql")), connection);
                await command.ExecuteNonQueryAsync();
            }
        }

        await using (var context = DbContextFactory.Create(connectionString))
        {
            Assert.Empty(await context.Database.GetPendingMigrationsAsync());
            Assert.False(context.Database.HasPendingModelChanges());

            var payment = await context.Payments.SingleAsync();
            Assert.Equal(40308481, payment.PayrexxGatewayId);
            context.OrderEmails.Add(OrderEmail.Create(order.Id, payment.Id, OrderEmailKind.Invoice));
            await context.SaveChangesAsync();
        }
    }

    private static string ThisFile([CallerFilePath] string path = "") => path;
}
