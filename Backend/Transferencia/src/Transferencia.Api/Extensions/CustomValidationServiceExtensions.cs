using FluentValidation;
using System.Diagnostics.CodeAnalysis;
using Transferencia.DomainServices.Commands;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class CustomValidationServiceExtensions
    {
        public static IServiceCollection AddCustomValidation(this IServiceCollection services)
        {
            var applicationAssembly = typeof(EfetuarTransferenciaCommand).Assembly;
            services.AddValidatorsFromAssembly(applicationAssembly);
            return services;
        }
    }
}
