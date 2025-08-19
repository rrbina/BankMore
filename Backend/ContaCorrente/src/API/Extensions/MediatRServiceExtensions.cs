using MediatR;
using System.Diagnostics.CodeAnalysis;
using DomainServices.Handlers;
using BankMore.Events.Behaviors;

namespace API.Extensions
{
    public static class MediatRServiceExtensions
    {
        [ExcludeFromCodeCoverage]
        public static IServiceCollection AddMediatRConfiguration(this IServiceCollection services)
        {
            var applicationAssembly = typeof(CadastrarContaCommandHandler).Assembly;

            services.AddMediatR(applicationAssembly);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}