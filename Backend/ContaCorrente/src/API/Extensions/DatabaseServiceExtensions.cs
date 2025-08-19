using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class DatabaseServiceExtensions
    {
        public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var dbSettings = configuration.GetSection("DatabaseSettings");
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ContaCorrenteDbContext>(options =>
                options.UseNpgsql(connectionString));
            
            return services;
        }
    }
}