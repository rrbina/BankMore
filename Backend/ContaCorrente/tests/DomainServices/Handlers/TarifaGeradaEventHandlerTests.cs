using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using BankMore.Events.Tarifa;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;

namespace DomainServices.Tests.Handlers
{
    public class TarifaGeradaEventHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarProcessarTarifaAsyncComEventoCorreto()
        {
            var evento = new TarifaGeradaEvent
            {
                IdTarifa = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 50.00m,
                Data = DateTime.UtcNow
            };

            var appServiceMock = new Mock<ITarifacaoAppService>();
            appServiceMock
                .Setup(s => s.ProcessarTarifaAsync(evento))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var handler = new TarifaGeradaEventHandler(appServiceMock.Object);

            await handler.Handle(evento);

            appServiceMock.Verify(s => s.ProcessarTarifaAsync(evento), Times.Once);
        }
    }
}