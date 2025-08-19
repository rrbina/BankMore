using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DomainServices.Commands;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Tests.Handlers
{
    public class InativarContaCorrenteCommandHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarInativarContaAsyncERetornarUnit()
        {
            var serviceMock = new Mock<IContaCorrenteAppService>();
            serviceMock
                .Setup(s => s.InativarContaAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var handler = new InativarContaCorrenteCommandHandler(serviceMock.Object);

            var command = new InativarContaCorrenteCommand
            {
                UsuarioId = Guid.NewGuid(),
                Senha = "senha123"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
            serviceMock.Verify(s => s.InativarContaAsync(command.UsuarioId, command.Senha), Times.Once);
        }
    }
}