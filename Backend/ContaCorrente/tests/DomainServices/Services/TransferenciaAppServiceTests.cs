using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DomainServices.Services;
using DomainServices.Services.Interfaces;
using CoreDomain.Interfaces.Repositories;
using BankMore.Events.Transferencia;
using BankMore.Events.MessageBus;
using CoreDomain.Entities;

namespace UnitTests.DomainServices.Services
{
    public class TransferenciaAppServiceTests
    {
        private readonly Mock<IMovimentacaoAppService> _movimentacaoServiceMock;
        private readonly Mock<IContaCorrenteRepository> _contaRepositoryMock;
        private readonly Mock<ISegurancaService> _segurancaServiceMock;
        private readonly Mock<IEventPublisher> _eventPublisherMock;
        private readonly Mock<IIdempotenciaRepository> _idempotenciaRepoMock;
        private readonly TransferenciaAppService _service;

        public TransferenciaAppServiceTests()
        {
            _movimentacaoServiceMock = new Mock<IMovimentacaoAppService>();
            _contaRepositoryMock = new Mock<IContaCorrenteRepository>();
            _segurancaServiceMock = new Mock<ISegurancaService>();
            _eventPublisherMock = new Mock<IEventPublisher>();
            _idempotenciaRepoMock = new Mock<IIdempotenciaRepository>();

            _service = new TransferenciaAppService(
                _movimentacaoServiceMock.Object,
                _contaRepositoryMock.Object,
                _segurancaServiceMock.Object,
                _eventPublisherMock.Object,
                _idempotenciaRepoMock.Object
            );
        }

        [Fact]
        public async Task ValidarTransferenciaAsync_JaProcessado_DeveRetornarSemPublicar()
        {
            var evt = new EfetuarTransferenciaEvent { IdRequisicao = Guid.NewGuid() };

            _idempotenciaRepoMock.Setup(r => r.ExisteAsync(evt.IdRequisicao)).ReturnsAsync(true);

            await _service.ValidarTransferenciaAsync(evt);

            _eventPublisherMock.Verify(p => p.PublishAsync(It.IsAny<object>()), Times.Never);
        }

        [Fact]
        public async Task ValidarTransferenciaAsync_ContasInexistentes_DevePublicarEventoComErro()
        {
            var evt = new EfetuarTransferenciaEvent
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 100,
                Senha = "senha"
            };

            _idempotenciaRepoMock.Setup(r => r.ExisteAsync(evt.IdRequisicao)).ReturnsAsync(false);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdOrigem)).ReturnsAsync(false);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdDestino)).ReturnsAsync(false);

            await _service.ValidarTransferenciaAsync(evt);

            _eventPublisherMock.Verify(p =>
                p.PublishAsync(It.Is<TransferenciaValidadaEvent>(e =>
                    e.message == "INVALID_ACCOUNT" &&
                    e.ContaCorrenteIdOrigem == evt.ContaCorrenteIdOrigem &&
                    e.ContaCorrenteIdDestino == evt.ContaCorrenteIdOrigem &&
                    e.Valor == evt.Valor &&
                    e.IdRequisicao == evt.IdRequisicao
                )),
                Times.Once);
        }

        [Fact]
        public async Task ValidarTransferenciaAsync_SenhaInvalida_DevePublicarEventoComErro()
        {
            var evt = new EfetuarTransferenciaEvent
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 200,
                Senha = "senha"
            };

            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _idempotenciaRepoMock.Setup(r => r.ExisteAsync(evt.IdRequisicao)).ReturnsAsync(false);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdOrigem)).ReturnsAsync(true);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdDestino)).ReturnsAsync(true);
            _contaRepositoryMock.Setup(r => r.ObterPorIdAsync(evt.ContaCorrenteIdOrigem)).ReturnsAsync(conta);
            _segurancaServiceMock.Setup(s => s.ValidaSenha(evt.Senha, conta.Salt, conta.SenhaHash)).Returns(false);

            await _service.ValidarTransferenciaAsync(evt);

            _eventPublisherMock.Verify(p =>
                p.PublishAsync(It.Is<TransferenciaValidadaEvent>(e => e.message == "USER_UNAUTHORIZED")),
                Times.Once);
        }

        [Fact]
        public async Task ValidarTransferenciaAsync_ContaOrigemInativa_DevePublicarEventoComErro()
        {
            var evt = new EfetuarTransferenciaEvent
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 200,
                Senha = "senha"
            };

            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");
            conta.Inativar();

            _idempotenciaRepoMock.Setup(r => r.ExisteAsync(evt.IdRequisicao)).ReturnsAsync(false);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdOrigem)).ReturnsAsync(true);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdDestino)).ReturnsAsync(true);
            _contaRepositoryMock.Setup(r => r.ObterPorIdAsync(evt.ContaCorrenteIdOrigem)).ReturnsAsync(conta);
            _segurancaServiceMock.Setup(s => s.ValidaSenha(evt.Senha, conta.Salt, conta.SenhaHash)).Returns(true);

            await _service.ValidarTransferenciaAsync(evt);

            _eventPublisherMock.Verify(p =>
                p.PublishAsync(It.Is<TransferenciaValidadaEvent>(e => e.message == "INACTIVE_ACCOUNT")),
                Times.Once);
        }

        [Fact]
        public async Task ValidarTransferenciaAsync_Valido_DevePublicarEventoSemErro()
        {
            var evt = new EfetuarTransferenciaEvent
            {
                IdRequisicao = Guid.NewGuid(),
                ContaCorrenteIdOrigem = Guid.NewGuid(),
                ContaCorrenteIdDestino = Guid.NewGuid(),
                Valor = 500,
                Senha = "senha"
            };

            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _idempotenciaRepoMock.Setup(r => r.ExisteAsync(evt.IdRequisicao)).ReturnsAsync(false);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdOrigem)).ReturnsAsync(true);
            _segurancaServiceMock.Setup(s => s.ExisteConta(evt.ContaCorrenteIdDestino)).ReturnsAsync(true);
            _contaRepositoryMock.Setup(r => r.ObterPorIdAsync(evt.ContaCorrenteIdOrigem)).ReturnsAsync(conta);
            _segurancaServiceMock.Setup(s => s.ValidaSenha(evt.Senha, conta.Salt, conta.SenhaHash)).Returns(true);

            await _service.ValidarTransferenciaAsync(evt);

            _eventPublisherMock.Verify(p =>
                p.PublishAsync(It.Is<TransferenciaValidadaEvent>(e => e.message == "")),
                Times.Once);
        }
    }
}