using System;
using System.Threading.Tasks;
using BankMore.Events.Transferencia;
using Moq;
using Transferencia.CoreDomain.Entities;
using Transferencia.CoreDomain.Interfaces.Repositories;
using Transferencia.DomainServices.Services;
using Xunit;
using BankMore.Events.MessageBus;

namespace Transferencia.UnitTests.DomainServices.Services
{
    public class TransferenciaAppServiceTests
    {
        private readonly Mock<ITransferenciaRepository> _transferenciaRepoMock;
        private readonly Mock<IIdempotenciaRepository> _idempotenciaRepoMock;
        private readonly Mock<IEventPublisher> _eventPublisherMock;
        private readonly TransferenciaAppService _service;

        public TransferenciaAppServiceTests()
        {
            _transferenciaRepoMock = new Mock<ITransferenciaRepository>();
            _idempotenciaRepoMock = new Mock<IIdempotenciaRepository>();
            _eventPublisherMock = new Mock<IEventPublisher>();

            _service = new TransferenciaAppService(
                _transferenciaRepoMock.Object,
                _idempotenciaRepoMock.Object,
                _eventPublisherMock.Object
            );
        }

        [Fact]
        public async Task EfetuarTransferenciaAsync_QuandoIdempotenciaExiste_NaoPublicaEvento()
        {
            var id = Guid.NewGuid();
            _idempotenciaRepoMock
                .Setup(r => r.ObterAsync(id))
                .ReturnsAsync(new Idempotencia());

            await _service.EfetuarTransferenciaAsync(id, Guid.NewGuid(), Guid.NewGuid(), 100, "senha");

            _eventPublisherMock.Verify(p => p.PublishAsync(It.IsAny<EfetuarTransferenciaEvent>()), Times.Never);
        }

        [Fact]
        public async Task EfetuarTransferenciaAsync_QuandoIdempotenciaNaoExiste_DevePublicarEvento()
        {
            var id = Guid.NewGuid();
            _idempotenciaRepoMock
                .Setup(r => r.ObterAsync(id))
                .ReturnsAsync((Idempotencia)null);

            await _service.EfetuarTransferenciaAsync(id, Guid.NewGuid(), Guid.NewGuid(), 100, "senha");

            _eventPublisherMock.Verify(p => p.PublishAsync(It.IsAny<EfetuarTransferenciaEvent>()), Times.Once);
        }
    }
}