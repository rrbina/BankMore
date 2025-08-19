using User = CoreDomain.Entities.Usuario;
using Moq;
using DomainServices.Handlers.Usuario;
using DomainServices.Commands.Usuario;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using BankMore.Events.Exceptions;
using BankMore.Events.Utils;
using MediatR;

namespace DomainServices.Tests.Handlers.Usuario
{
    public class AlterarSenhaCommandHandlerTests
    {
        [Fact]
        public async Task Handle_DeveAlterarSenhaERetornarUnit()
        {
            var senhaAtual = "senhaAntiga";
            var novaSenha = "senhaNova";
            var saltAntigo = SHA256Utility.GerarSalt();
            var hashAtual = SHA256Utility.CalcularHash(senhaAtual, saltAntigo);

            var conta = new ContaCorrente(Guid.NewGuid(), hashAtual, saltAntigo);
            var usuario = new User { ContaCorrente = conta };

            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(usuario);
            repoMock.Setup(r => r.AtualizarAsync(usuario)).Returns(Task.CompletedTask);

            var handler = new AlterarSenhaCommandHandler(repoMock.Object);

            var command = new AlterarSenhaCommand
            {
                ContaId = Guid.NewGuid(),
                SenhaAtual = senhaAtual,
                NovaSenha = novaSenha
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
            repoMock.Verify(r => r.AtualizarAsync(usuario), Times.Once);
        }

        [Fact]
        public async Task Handle_ComSenhaInvalida_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hashErrado", "salt");
            var usuario = new User { ContaCorrente = conta };

            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(usuario);

            var handler = new AlterarSenhaCommandHandler(repoMock.Object);

            var command = new AlterarSenhaCommand
            {
                ContaId = Guid.NewGuid(),
                SenhaAtual = "senhaIncorreta",
                NovaSenha = "novaSenha"
            };

            await Assert.ThrowsAsync<BankMoreException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ContaInvalida_DeveLancarExcecao()
        {
            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((User)null);

            var handler = new AlterarSenhaCommandHandler(repoMock.Object);

            var command = new AlterarSenhaCommand
            {
                ContaId = Guid.NewGuid(),
                SenhaAtual = "senha",
                NovaSenha = "novaSenha"
            };

            await Assert.ThrowsAsync<BankMoreException>(() => handler.Handle(command, CancellationToken.None));
        }
    }
}