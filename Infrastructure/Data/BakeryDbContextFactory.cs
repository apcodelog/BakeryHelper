using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data;

public class BakeryDbContextFactory : IDesignTimeDbContextFactory<BakeryDbContext>
{
    public BakeryDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(Assembly.GetExecutingAssembly())
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<BakeryDbContext>();
        optionsBuilder.UseNpgsql(configuration.GetConnectionString("pgsql"));

        return new BakeryDbContext(optionsBuilder.Options);
    }
}
