using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Transferencia.DomainServices.Commands;
using Transferencia.DomainServices.Handlers;
using Transferencia.DomainServices.Services.Interfaces;
using Xunit;
using MediatR;

namespace Transferencia.UnitTests.DomainServices.Handlers
{
    public class EfetuarTransferenciaCommandHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarServicoComParametrosEretornarUnit()
        {
            var serviceMock = new Mock<ITransferenciaAppService>();
            var handler = new EfetuarTransferenciaCommandHandler(serviceMock.Object);

            var command = new EfetuarTransferenciaCommand
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 250.75m,
                Senha = "senhaSegura"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            serviceMock.Verify(s => s.EfetuarTransferenciaAsync(
                command.IdRequisicao,
                command.ContaCorrenteIdOrigem,
                command.ContaCorrenteIdDestino,
                command.Valor,
                command.Senha
            ), Times.Once);

            Assert.Equal(Unit.Value, result);
        }
    }
}