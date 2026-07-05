using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


namespace Infrastructure.Persistance
{
    public class AppDbContextDesignFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var basepath = Path.Combine(Directory.GetCurrentDirectory(), "../Server");

            string Environments = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT" ?? "Development")!;
            var configs = new ConfigurationBuilder()
                .SetBasePath(basepath)
                .AddJsonFile("appsettings.json")
                .AddJsonFile($"appsettings.{Environments}.json")
                .Build();

            var dbOptions = new DbContextOptionsBuilder<AppDbContext>();

            var connectionString = configs.GetConnectionString("DefaultConnection");

            dbOptions.UseNpgsql(connectionString);

            return new AppDbContext(dbOptions.Options);
        }
    }
}
