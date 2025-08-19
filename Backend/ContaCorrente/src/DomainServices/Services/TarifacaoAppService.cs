using System;
using System.Threading.Tasks;
using BankMore.Events.MessageBus;
using BankMore.Events.Tarifa;
using BankMore.Events.Transferencia;
using BankMore.Events.Utils;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services.Interfaces;

namespace DomainServices.Services
{
    public class TarifacaoAppService : ITarifacaoAppService
    {
        private readonly IIdempotenciaRepository _idempotenciaRepo;
        private readonly IMovimentacaoAppService _movimentacaoService;

        public TarifacaoAppService(
            IIdempotenciaRepository idempotenciaRepo,
            IMovimentacaoAppService movimentacaoService)
        {
            _idempotenciaRepo = idempotenciaRepo;
            _movimentacaoService = movimentacaoService;
        }

        public async Task ProcessarTarifaAsync(TarifaGeradaEvent @event)
        {           
            if (await _idempotenciaRepo.ExisteAsync(@event.IdTarifa))
                return;

            var requisicaoId = GerarIdRequisicao(@event);

            await _movimentacaoService.MovimentarAsync(
                Guid.Empty,
                @event.ContaCorrenteId,
                requisicaoId,
                TipoMovimento.Debito,
                @event.Valor,
                string.Empty
            );
        }

        private Guid GerarIdRequisicao(TarifaGeradaEvent @event)
        {
            var composite = $"{@event.ContaCorrenteId}-{DateTime.UtcNow:yyyyMMddHHmmss}";
            return SHA256Utility.CreateDeterministicGuid(composite);
        }
    }
}