using BankMore.Events.MessageBus;
using BankMore.Events.Tarifa;
using BankMore.Events.Transferencia;
using DomainServices.Handlers;
using Rebus.Config;
using Rebus.Kafka;
using Rebus.Retry.Simple;
using Rebus.Routing.TypeBased;
using System.Diagnostics.CodeAnalysis;

namespace DeveloperStore.Sales.Consumer.API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class RebusServiceExtensions
    {
        public static IServiceCollection AddRebusConfiguration(this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration["Kafka:BootstrapServers"];
            var queueName = configuration["Kafka:Topic"];

            services.AddRebus(configure =>

                configure
                    .Transport(t => t.UseKafka(connectionString, queueName))
                .Routing(r => r.TypeBased()
                        .Map<TarifaGeradaEvent>(queueName)
                        .Map<TarifaProcessadaEvent>(queueName)
                        .Map<TransferenciaValidadaEvent>(queueName)
                        .Map<EfetuarTransferenciaEvent>(queueName)
                    )
                    .Options(o =>
                    {
                        o.SetNumberOfWorkers(1);
                        o.SetMaxParallelism(1);
                        o.RetryStrategy(maxDeliveryAttempts: 3);
                    })
            );


            services.AutoRegisterHandlersFromAssemblyOf<CadastrarContaCommandHandler>();
            services.AddScoped<IEventPublisher, RebusEventPublisher>();

            return services;
        }

        public static void UseLifetimeOnStartup(this WebApplication app)
        {
            app.Lifetime.ApplicationStarted.Register(() =>
            {
                Console.WriteLine("ContaCorrente iniciado e ouvindo eventos...");
            });
            app.Lifetime.ApplicationStopping.Register(() =>
            {
                Console.WriteLine("ContaCorrente está sendo finalizado...");
            });
        }
    }
}
