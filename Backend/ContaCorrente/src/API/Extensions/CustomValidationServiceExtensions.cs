using DomainServices.Validators;
using FluentValidation;
using System.Diagnostics.CodeAnalysis;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class CustomValidationServiceExtensions
    {
        public static IServiceCollection AddCustomValidation(this IServiceCollection services)
        {
            var applicationAssembly = typeof(CadastrarContaCorrenteCommandValidator).Assembly;
            services.AddValidatorsFromAssembly(applicationAssembly);
            return services;
        }
    }
}
