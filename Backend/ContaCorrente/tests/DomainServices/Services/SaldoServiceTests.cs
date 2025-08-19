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
    public class SaldoServiceTests
    {
        private readonly Mock<ISaldoRepository> _saldoRepoMock;
        private readonly Mock<IContaCorrenteRepository> _contaRepoMock;
        private readonly Mock<ISegurancaService> _segurancaServiceMock;
        private readonly Mock<IIdempotenciaRepository> _idempotenciaRepoMock;
        private readonly SaldoService _service;

        public SaldoServiceTests()
        {
            _saldoRepoMock = new Mock<ISaldoRepository>();
            _contaRepoMock = new Mock<IContaCorrenteRepository>();
            _segurancaServiceMock = new Mock<ISegurancaService>();
            _idempotenciaRepoMock = new Mock<IIdempotenciaRepository>();

            _service = new SaldoService(
                _saldoRepoMock.Object,
                _idempotenciaRepoMock.Object,
                _segurancaServiceMock.Object
            );

            typeof(SaldoService)
                .GetField("_contaRepository", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(_service, _contaRepoMock.Object);
        }

        [Fact]
        public async Task ObterPorIdAsync_ComSaldoInvalido_DeveLancarExcecao()
        {
            _saldoRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((Saldo)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.ObterPorIdAsync(Guid.NewGuid(), "senha"));
        }

        [Fact]
        public async Task ObterPorUsuarioIdAsync_UsuarioInvalido_DeveLancarExcecao()
        {
            _contaRepoMock.Setup(r => r.ObterPorUsuarioIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.ObterPorUsuarioIdAsync(Guid.NewGuid(), "senha"));
        }

        [Fact]
        public async Task ObterPorContaCorrenteIdAsync_ContaInvalida_DeveLancarExcecao()
        {
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.ObterPorContaCorrenteIdAsync(Guid.NewGuid(), "senha"));
        }

        [Fact]
        public async Task AdicionarAsync_ContaInvalida_DeveLancarExcecao()
        {
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.AdicionarAsync(new Saldo { ContaCorrenteId = Guid.NewGuid() }, "senha"));
        }

        [Fact]
        public async Task AtualizarAsync_ContaInvalida_DeveLancarExcecao()
        {
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.AtualizarAsync(new Saldo { ContaCorrenteId = Guid.NewGuid() }, "senha"));
        }

        [Fact]
        public async Task RemoverAsync_ContaInvalida_DeveLancarExcecao()
        {
            _contaRepoMock.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>())).ReturnsAsync((ContaCorrente)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.RemoverAsync(new Saldo { ContaCorrenteId = Guid.NewGuid() }, "senha"));
        }

        [Fact]
        public async Task EstornarAsync_Credito_DeveAtualizarESalvar()
        {
            var saldo = new Saldo { Credito = 0 };
            _saldoRepoMock.Setup(r => r.ObterPorContaCorrenteIdAsync(It.IsAny<Guid>())).ReturnsAsync(saldo);
            _saldoRepoMock.Setup(r => r.AtualizarAsync(saldo)).Returns(Task.CompletedTask);
            _idempotenciaRepoMock.Setup(r => r.RegistrarAsync(It.IsAny<Idempotencia>())).Returns(Task.CompletedTask);

            await _service.EstornarAsync(Guid.NewGuid(), Guid.NewGuid(), 100, TipoMovimento.Credito);

            Assert.Equal(100, saldo.Credito);
        }

        [Fact]
        public async Task EstornarAsync_Debito_DeveAtualizarESalvar()
        {
            var saldo = new Saldo { Debito = 0 };
            _saldoRepoMock.Setup(r => r.ObterPorContaCorrenteIdAsync(It.IsAny<Guid>())).ReturnsAsync(saldo);
            _saldoRepoMock.Setup(r => r.AtualizarAsync(saldo)).Returns(Task.CompletedTask);
            _idempotenciaRepoMock.Setup(r => r.RegistrarAsync(It.IsAny<Idempotencia>())).Returns(Task.CompletedTask);

            await _service.EstornarAsync(Guid.NewGuid(), Guid.NewGuid(), 100, TipoMovimento.Debito);

            Assert.Equal(-100, saldo.Debito);
        }
    }
}