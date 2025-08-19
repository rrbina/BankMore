using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DomainServices.Handlers;
using DomainServices.Commands.Usuario;
using DomainServices.Services.Interfaces;

namespace DomainServices.Tests.Handlers
{
    public class CadastrarUsuarioCommandHandlerTests
    {
        [Fact]
        public async Task Handle_DeveChamarCadastrarAsyncERetornarId()
        {
            var expectedId = Guid.NewGuid();

            var serviceMock = new Mock<IUsuarioAppService>();
            serviceMock
                .Setup(s => s.CadastrarAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()))
                .ReturnsAsync(expectedId);

            var handler = new CadastrarUsuarioCommandHandler(serviceMock.Object);

            var command = new CadastrarUsuarioCommand
            {
                Nome = "Ana",
                Endereco = "Rua B",
                Cpf = "11144477735"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(expectedId, result);

            serviceMock.Verify(s => s.CadastrarAsync(
                command.Nome,
                command.Endereco,
                command.Cpf), Times.Once);
        }
    }
}