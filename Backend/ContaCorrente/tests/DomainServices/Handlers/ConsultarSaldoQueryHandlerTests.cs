using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Queries;

namespace DomainServices.Tests.Queries
{
    public class ConsultarSaldoQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ContaValidaERetornaSaldo_DeveRetornarResultadoCorreto()
        {
            var usuarioId = Guid.NewGuid();
            var contaId = Guid.NewGuid();
            var usuario = new Usuario { Nome = "João" };
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt")
            {
                Id = contaId,
                Numero = "1234567890",
                Ativo = true,
                Usuario = usuario
            };

            var contaRepoMock = new Mock<IContaCorrenteRepository>();
            contaRepoMock.Setup(r => r.ObterPorIdAsync(usuarioId)).ReturnsAsync(conta);

            var movRepoMock = new Mock<IMovimentoRepository>();
            movRepoMock.Setup(r => r.CalcularSaldoAsync(contaId)).ReturnsAsync(500.75m);

            var handler = new ConsultarSaldoQueryHandler(contaRepoMock.Object, movRepoMock.Object);
            var query = new ConsultarSaldoQuery { UsuarioId = usuarioId };

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal("1234567890", result.NumeroConta);
            Assert.Equal("João", result.NomeTitular);
            Assert.Equal(500.75m, result.Saldo);
            Assert.True(result.DataConsulta <= DateTime.UtcNow);
        }

        [Fact]
        public async Task Handle_ContaNaoEncontrada_DeveLancarExcecao()
        {
            var contaRepoMock = new Mock<IContaCorrenteRepository>();
            contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            var movRepoMock = new Mock<IMovimentoRepository>();

            var handler = new ConsultarSaldoQueryHandler(contaRepoMock.Object, movRepoMock.Object);
            var query = new ConsultarSaldoQuery { UsuarioId = Guid.NewGuid() };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(query, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ContaInativa_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt")
            {
                Id = Guid.NewGuid(),
                Numero = "1234567890",
                Ativo = false,
                Usuario = new Usuario { Nome = "João" }
            };

            var contaRepoMock = new Mock<IContaCorrenteRepository>();
            contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);

            var movRepoMock = new Mock<IMovimentoRepository>();

            var handler = new ConsultarSaldoQueryHandler(contaRepoMock.Object, movRepoMock.Object);
            var query = new ConsultarSaldoQuery { UsuarioId = Guid.NewGuid() };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(query, CancellationToken.None));
        }
    }
}