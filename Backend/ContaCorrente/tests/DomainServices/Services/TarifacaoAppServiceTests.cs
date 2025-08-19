using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services;
using DomainServices.Services.Interfaces;
using BankMore.Events.Tarifa;

namespace UnitTests.DomainServices.Services
{
    public class TarifacaoAppServiceTests
    {
        private readonly Mock<IIdempotenciaRepository> _idempRepoMock;
        private readonly Mock<IMovimentacaoAppService> _movimentacaoServiceMock;
        private readonly TarifacaoAppService _service;

        public TarifacaoAppServiceTests()
        {
            _idempRepoMock = new Mock<IIdempotenciaRepository>();
            _movimentacaoServiceMock = new Mock<IMovimentacaoAppService>();

            _service = new TarifacaoAppService(
                _idempRepoMock.Object,
                _movimentacaoServiceMock.Object
            );
        }

        [Fact]
        public async Task ProcessarTarifaAsync_TarifaJaProcessada_DeveRetornarSemExecutarMovimentacao()
        {
            var @event = new TarifaGeradaEvent
            {
                IdTarifa = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 25
            };

            _idempRepoMock.Setup(r => r.ExisteAsync(@event.IdTarifa))
                .ReturnsAsync(true);

            await _service.ProcessarTarifaAsync(@event);

            _movimentacaoServiceMock.Verify(
                m => m.MovimentarAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<TipoMovimento>(),
                    It.IsAny<decimal>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task ProcessarTarifaAsync_TarifaNova_DeveExecutarMovimentacao()
        {
            var @event = new TarifaGeradaEvent
            {
                IdTarifa = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 25
            };

            _idempRepoMock.Setup(r => r.ExisteAsync(@event.IdTarifa))
                .ReturnsAsync(false);

            _movimentacaoServiceMock
                .Setup(m => m.MovimentarAsync(
                    It.IsAny<Guid>(),
                    @event.ContaCorrenteId,
                    It.IsAny<Guid>(),
                    TipoMovimento.Debito,
                    @event.Valor,
                    string.Empty
                )).Returns(Task.CompletedTask);

            await _service.ProcessarTarifaAsync(@event);

            _movimentacaoServiceMock.Verify(
                m => m.MovimentarAsync(
                    Guid.Empty,
                    @event.ContaCorrenteId,
                    It.IsAny<Guid>(),
                    TipoMovimento.Debito,
                    @event.Valor,
                    string.Empty),
                Times.Once);
        }
    }
}