using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace DeveloperStore.Sales.Infrastructure.Persistence
{
    [ExcludeFromCodeCoverage]
    public static class ContaCorrenteDbContextSeed
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ContaCorrenteDbContext>();

            context.Database.Migrate();


            context.SaveChanges();            
        }
    }
}