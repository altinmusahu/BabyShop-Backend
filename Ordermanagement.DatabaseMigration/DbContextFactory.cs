using BabyShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BabyShop.DatabaseMigration;

public static class DbContextFactory
{
    /// <summary>
    /// Creates a BabyShopDbContext whose migrations live in this assembly
    /// </summary>
    public static BabyShopDbContext Create(string connectionString)
    {
        var options = new DbContextOptionsBuilder<BabyShopDbContext>()
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(DbContextFactory).Assembly.GetName().Name))
            .Options;

        return new BabyShopDbContext(options);
    }
}
