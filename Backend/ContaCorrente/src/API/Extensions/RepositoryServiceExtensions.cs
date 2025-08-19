using System.Diagnostics.CodeAnalysis;
using CoreDomain.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class RepositoryServiceExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IContaCorrenteRepository, ContaCorrenteRepository>();
            services.AddScoped<IIdempotenciaRepository, IdempotenciaRepository>();
            services.AddScoped<IMovimentoRepository, MovimentoRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ISaldoRepository, SaldoRepository>();

            return services;
        }
    }
}