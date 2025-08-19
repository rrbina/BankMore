using DomainServices.Services;
using DomainServices.Services.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IContaCorrenteAppService, ContaCorrenteAppService>();
            services.AddScoped<IIdempotenciaAppService, IdempotenciaAppService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IMovimentacaoAppService, MovimentacaoAppService>();
            services.AddScoped<ITarifacaoAppService, TarifacaoAppService>();
            services.AddScoped<ITransferenciaAppService, TransferenciaAppService>();
            services.AddScoped<IUsuarioAppService, UsuarioAppService>();
            services.AddScoped<ISaldoService, SaldoService>();
            services.AddScoped<ISegurancaService, SegurancaService>();
            return services;
        }
    }
}