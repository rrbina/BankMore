using System;
using System.Threading.Tasks;
using BankMore.Events.Transferencia;
using CoreDomain.Enums;
using DomainServices.Handlers;
using Moq;
using Transferencia.DomainServices.Services.Interfaces;
using Xunit;

namespace Transferencia.UnitTests.DomainServices.Handlers
{
    public class TransferenciaConcluidaEventHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarProcessarAsyncComEvento()
        {
            var appServiceMock = new Mock<ITransferenciaAppService>();
            var handler = new TransferenciaConcluidaEventHandler(appServiceMock.Object);

            var evento = new TransferenciaValidadaEvent
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 100,
                Data = DateTime.UtcNow,
                TipoMovimento = TipoMovimento.Debito,
                message = "OK"
            };

            await handler.Handle(evento);

            appServiceMock.Verify(s => s.ProcessarAsync(evento), Times.Once);
        }
    }
}