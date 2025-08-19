using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DomainServices.Commands;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;

namespace DomainServices.Tests.Handlers
{
    public class CadastrarContaCommandHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarCadastrarAsyncERetornarId()
        {
            var expectedId = Guid.NewGuid();

            var serviceMock = new Mock<IContaCorrenteAppService>();
            serviceMock
                .Setup(s => s.CadastrarAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .ReturnsAsync(expectedId);

            var handler = new CadastrarContaCommandHandler(serviceMock.Object);

            var command = new CadastrarContaCommand
            {
                Nome = "João",
                Endereco = "Rua ABC",
                Cpf = "11144477735",
                Senha = "senha123"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(expectedId, result);

            serviceMock.Verify(s => s.CadastrarAsync(
                command.Nome,
                command.Endereco,
                command.Cpf,
                command.Senha), Times.Once);
        }
    }
}