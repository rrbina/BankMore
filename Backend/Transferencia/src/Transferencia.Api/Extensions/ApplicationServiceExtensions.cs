using System.Diagnostics.CodeAnalysis;
using Transferencia.DomainServices.Services.Interfaces;
using Transferencia.DomainServices.Services;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITransferenciaAppService, TransferenciaAppService>();

            return services;
        }
    }
}