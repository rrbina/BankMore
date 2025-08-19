using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using Transferencia.Infrastructure.Persistence.Context;

namespace Transferencia.Infrastructure.Persistence.Context
{
    public class TransferenciaDbContextFactory : IDesignTimeDbContextFactory<TransferenciaDbContext>
    {
        public TransferenciaDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<TransferenciaDbContext>();
            optionsBuilder.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));

            return new TransferenciaDbContext(optionsBuilder.Options);
        }
    }
}