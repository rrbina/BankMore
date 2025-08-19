using BankMore.Events.Behaviors;
using MediatR;
using System.Diagnostics.CodeAnalysis;
using Transferencia.DomainServices.Commands;
namespace API.Extensions
{
    public static class MediatRServiceExtensions
    {
        [ExcludeFromCodeCoverage]
        public static IServiceCollection AddMediatRConfiguration(this IServiceCollection services)
        {
            var applicationAssembly = typeof(EfetuarTransferenciaCommand).Assembly;

            services.AddMediatR(applicationAssembly);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}