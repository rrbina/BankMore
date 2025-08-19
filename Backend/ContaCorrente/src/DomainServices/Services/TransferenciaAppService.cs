using System.Threading.Tasks;
using BankMore.Events.MessageBus;
using BankMore.Events.Transferencia;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Rebus.Messages;

namespace DomainServices.Services
{
    public class TransferenciaAppService : ITransferenciaAppService
    {
        private readonly IMovimentacaoAppService _movimentacaoService;
        private readonly IIdempotenciaRepository _idempotenciaRepo;
        private readonly IContaCorrenteRepository _contaRepository;
        private readonly ISegurancaService _segurancaService;
        private readonly IEventPublisher _eventPublisher;

        public TransferenciaAppService(
            IMovimentacaoAppService movimentacaoService,
            IContaCorrenteRepository contaRepository,
            ISegurancaService segurancaService,
            IEventPublisher eventPublisher,
            IIdempotenciaRepository idempotenciaRepo)
        {
            _movimentacaoService = movimentacaoService;
            _contaRepository = contaRepository;
            _idempotenciaRepo = idempotenciaRepo;
            _segurancaService = segurancaService;
            _eventPublisher = eventPublisher;
        }

        public async Task ValidarTransferenciaAsync(EfetuarTransferenciaEvent @event)
        {
            if (await _idempotenciaRepo.ExisteAsync(@event.IdRequisicao))
                return;

            TransferenciaValidadaEvent evento = new();
            evento.ContaCorrenteIdOrigem = @event.ContaCorrenteIdOrigem;
            evento.ContaCorrenteIdDestino = @event.ContaCorrenteIdOrigem;
            evento.Valor = @event.Valor;
            evento.IdRequisicao = @event.IdRequisicao;

            var message = string.Empty;
            var existeContaOrigem = await _segurancaService.ExisteConta(@event.ContaCorrenteIdOrigem);
            var existeContaDestino = await _segurancaService.ExisteConta(@event.ContaCorrenteIdDestino);

            if (!existeContaOrigem)
                message = "INVALID_ACCOUNT";

            if (!existeContaDestino)
                message = "INVALID_ACCOUNT";

            if(existeContaDestino && existeContaOrigem)
            {
                var ContaCorrenteOrigem = await _contaRepository.ObterPorIdAsync(@event.ContaCorrenteIdOrigem);

                var senhaValida = _segurancaService.ValidaSenha(@event.Senha, ContaCorrenteOrigem.Salt, ContaCorrenteOrigem.SenhaHash);

                if (!senhaValida)
                    message = "USER_UNAUTHORIZED";

                if(!ContaCorrenteOrigem.Ativo)
                    message = "INACTIVE_ACCOUNT";
            }

            evento.message = message;
            await _eventPublisher.PublishAsync(evento);            
        }
    }
}