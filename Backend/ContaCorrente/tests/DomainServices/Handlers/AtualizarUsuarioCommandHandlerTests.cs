using Moq;
using CoreDomain.Interfaces.Repositories;
using CoreDomain.ValueObjects;
using DomainServices.Commands.Usuario;
using DomainServices.Handlers;

namespace DomainServices.Tests.Handlers
{
    public class AtualizarUsuarioCommandHandlerTests
    {
        [Fact]
        public async Task Handle_UsuarioExistente_DeveAtualizarDadosERetornarId()
        {
            var usuarioId = Guid.NewGuid();
            var usuario = new CoreDomain.Entities.Usuario
            {
                Id = usuarioId,
                Nome = "Antigo",
                Endereco = "Rua Velha",
                Cpf = new CPF("11144477735")
            };

            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.ObterPorIdAsync(usuarioId)).ReturnsAsync(usuario);
            repoMock.Setup(r => r.AtualizarAsync(usuario)).Returns(Task.CompletedTask);

            var handler = new AtualizarUsuarioCommandHandler(repoMock.Object);

            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = usuarioId,
                Nome = "Novo Nome",
                Endereco = "Nova Rua",
                Cpf = "11144477735"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(usuarioId, result);
            Assert.Equal("Novo Nome", usuario.Nome);
            Assert.Equal("Nova Rua", usuario.Endereco);
            Assert.Equal("11144477735", usuario.Cpf.Valor);
            repoMock.Verify(r => r.AtualizarAsync(usuario), Times.Once);
        }

        [Fact]
        public async Task Handle_UsuarioNaoEncontrado_DeveLancarExcecao()
        {
            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((CoreDomain.Entities.Usuario)null);

            var handler = new AtualizarUsuarioCommandHandler(repoMock.Object);

            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "Nome",
                Endereco = "Endereço",
                Cpf = "11144477735"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}