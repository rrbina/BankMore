using System.Diagnostics.CodeAnalysis;
using Transferencia.CoreDomain.Interfaces.Repositories;
using Transferencia.Infrastructure.Persistence.Repositories;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class RepositoryServiceExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<ITransferenciaRepository, TransferenciaRepository>();
            services.AddScoped<IIdempotenciaRepository, IdempotenciaRepository>();

            return services;
        }
    }
}