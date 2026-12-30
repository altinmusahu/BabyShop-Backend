using BabyShop.DatabaseMigration;
using Microsoft.EntityFrameworkCore;
using MysticMind.PostgresEmbed;
using Npgsql;

namespace BabyShop.Tests.Support;

/// <summary>
/// One real PostgreSQL server on this computer for all tests (downloaded once, no Docker needed). Each test class gets its own
/// database, made by the migrations. The connection strings in appsettings are never used
/// </summary>
public static class TestDatabase
{
    private static readonly Lazy<Task<PgServer>> Server = new(async () =>
    {
        var server = new PgServer(new PgServerOptions { PgVersion = "17", ClearInstanceDirOnStop = true });
        await server.StartAsync();

        return server;
    });

    /// <summary>
    /// Called once after the last test (see TestRun): a server left behind would keep running, with its data, until the computer restarts
    /// </summary>
    public static async Task Stop()
    {
        if (Server.IsValueCreated)
            await (await Server.Value).StopAsync();
    }

    /// <param name="migration">Stop at this migration, null for all of them</param>
    public static async Task<string> Create(string? migration = null)
    {
        var name = $"test_{Guid.NewGuid():N}";
        var server = (await Server.Value).ConnectionString;

        await using (var connection = new NpgsqlConnection(server))
        {
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand($"CREATE DATABASE {name}", connection);
            await command.ExecuteNonQueryAsync();
        }

        var connectionString = new NpgsqlConnectionStringBuilder(server) { Database = name, MaxPoolSize = 20 }.ConnectionString;

        await using var context = DbContextFactory.Create(connectionString);
        await context.Database.MigrateAsync(migration);

        return connectionString;
    }
}
