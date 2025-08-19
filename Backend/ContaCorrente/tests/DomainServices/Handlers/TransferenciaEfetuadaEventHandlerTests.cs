using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using BankMore.Events.Transferencia;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;
using CoreDomain.Enums;

namespace DomainServices.Tests.Handlers
{
    public class TransferenciaEfetuadaEventHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarValidarTransferenciaAsyncComEvento()
        {
            var evento = new EfetuarTransferenciaEvent
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 100.00m,
                Data = DateTime.UtcNow,
                TipoMovimento = TipoMovimento.Credito,
                Senha = "senha123"
            };

            var serviceMock = new Mock<ITransferenciaAppService>();
            serviceMock
                .Setup(s => s.ValidarTransferenciaAsync(evento))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var handler = new TransferenciaEfetuadaEventHandler(serviceMock.Object);

            await handler.Handle(evento);

            serviceMock.Verify(s => s.ValidarTransferenciaAsync(evento), Times.Once);
        }
    }
}