using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services;
using DomainServices.Services.Interfaces;

namespace UnitTests.DomainServices.Services
{
    public class MovimentacaoAppServiceTests
    {
        private readonly Mock<IContaCorrenteRepository> _contaRepoMock;
        private readonly Mock<IMovimentoRepository> _movRepoMock;
        private readonly Mock<IIdempotenciaRepository> _idempRepoMock;
        private readonly Mock<ISegurancaService> _segurancaServiceMock;
        private readonly Mock<ISaldoService> _saldoServiceMock;
        private readonly MovimentacaoAppService _service;

        public MovimentacaoAppServiceTests()
        {
            _contaRepoMock = new Mock<IContaCorrenteRepository>();
            _movRepoMock = new Mock<IMovimentoRepository>();
            _idempRepoMock = new Mock<IIdempotenciaRepository>();
            _segurancaServiceMock = new Mock<ISegurancaService>();
            _saldoServiceMock = new Mock<ISaldoService>();

            _service = new MovimentacaoAppService(
                _contaRepoMock.Object,
                _movRepoMock.Object,
                _segurancaServiceMock.Object,
                _idempRepoMock.Object,
                _saldoServiceMock.Object
            );
        }

        [Fact]
        public async Task MovimentarAsync_IdempotenteJaRegistrado_DeveRetornar()
        {
            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Idempotencia());

            await _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), TipoMovimento.Credito, 100, "senha");
        }

        [Fact]
        public async Task MovimentarAsync_ContaOrigemNula_DeveLancarExcecao()
        {
            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), TipoMovimento.Credito, 100, "senha"));
        }

        [Fact]
        public async Task MovimentarAsync_ContaOrigemInativa_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");
            conta.Inativar();

            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), conta.Id, TipoMovimento.Credito, 100, "senha"));
        }

        [Fact]
        public async Task MovimentarAsync_ContaDestinoNula_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), TipoMovimento.Credito, 100, "senha"));
        }

        [Fact]
        public async Task MovimentarAsync_ContaDestinoInativa_DeveLancarExcecao()
        {
            var contaOrigem = new ContaCorrente(Guid.NewGuid(), "hash", "salt");
            var contaDestino = new ContaCorrente(Guid.NewGuid(), "hash", "salt");
            contaDestino.Inativar();

            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync(contaOrigem);
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(contaDestino);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), contaDestino.Id, TipoMovimento.Credito, 100, "senha"));
        }

        [Fact]
        public async Task MovimentarAsync_ValorInvalido_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), conta.Id, TipoMovimento.Credito, 0, "senha"));
        }

        [Fact]
        public async Task MovimentarAsync_SenhaInvalida_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);
            _segurancaServiceMock.Setup(s => s.ValidaSenha("senha", conta.Salt, conta.SenhaHash)).Returns(false);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), conta.Id, TipoMovimento.Credito, 100, "senha"));
        }

        [Fact]
        public async Task MovimentarAsync_TipoCreditoMesmaConta_DeveLancarExcecao()
        {
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _idempRepoMock.Setup(r => r.ObterAsync(It.IsAny<Guid>())).ReturnsAsync((Idempotencia)null);
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync(conta);
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(conta.Id)).ReturnsAsync(conta);
            _segurancaServiceMock.Setup(s => s.ValidaSenha("senha", conta.Salt, conta.SenhaHash)).Returns(true);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.MovimentarAsync(Guid.NewGuid(), Guid.NewGuid(), conta.Id, TipoMovimento.Credito, 100, "senha"));
        }       
    }
}