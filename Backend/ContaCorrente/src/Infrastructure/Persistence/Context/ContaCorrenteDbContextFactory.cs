using CoreDomain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace DeveloperStore.Sales.Infrastructure.Persistence
{
    [ExcludeFromCodeCoverage]
    public class ContaCorrenteDbContextFactory : IDesignTimeDbContextFactory<ContaCorrenteDbContext>
    {
        public ContaCorrenteDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../DeveloperStore.Sales.API"))
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ContaCorrenteDbContext>();
            optionsBuilder.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));

            return new ContaCorrenteDbContext(optionsBuilder.Options);
        }
    }
}
