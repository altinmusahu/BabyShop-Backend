using BabyShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BabyShop.DatabaseMigration;

/// <summary>
/// Used by the dotnet-ef tools (migrations add / script / database update)
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<BabyShopDbContext>
{
    public BabyShopDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("BabyShop")
            ?? throw new InvalidOperationException("Connection string 'BabyShop' was not found in appsettings.json.");

        return DbContextFactory.Create(connectionString);
    }
}
