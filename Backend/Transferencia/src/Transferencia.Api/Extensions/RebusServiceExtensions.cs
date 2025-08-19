using BankMore.Events.MessageBus;
using BankMore.Events.Transferencia;
using Rebus.Config;
using Rebus.Kafka;
using Rebus.Routing.TypeBased;
using System.Diagnostics.CodeAnalysis;

namespace API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class RebusServiceExtensions
    {
        public static IServiceCollection AddRebusConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration["Kafka:BootstrapServers"];
            var queueName = configuration["Kafka:Topic"];

            services.AddRebus(configure =>
                configure
                    .Transport(t => t.UseKafka(connectionString, queueName))
                    .Routing(r => r.TypeBased()
                        .Map<TransferenciaValidadaEvent>(queueName)
                        .Map<EfetuarTransferenciaEvent>(queueName)
                    )
            );

            services.AddScoped<IEventPublisher, RebusEventPublisher>();
            return services;
        }
    }
}