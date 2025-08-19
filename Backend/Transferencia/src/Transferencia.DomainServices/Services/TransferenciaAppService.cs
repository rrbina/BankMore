using System;
using System.Threading.Tasks;
using BankMore.Events.Transferencia;
using Transferencia.CoreDomain.Interfaces.Repositories;
using Transferencia.DomainServices.Services.Interfaces;
using Entities = Transferencia.CoreDomain.Entities;
using BankMore.Events.MessageBus;
using System.Drawing;
using Transferencia.CoreDomain.Entities;
using System.Text.Json;
using CoreDomain.Enums;

namespace Transferencia.DomainServices.Services
{
    public class TransferenciaAppService : ITransferenciaAppService
    {
        private readonly ITransferenciaRepository _transferenciaRepository;
        private readonly IEventPublisher _eventPublisher;
        private readonly IIdempotenciaRepository _idempotenciaRepository;

        public TransferenciaAppService(
            ITransferenciaRepository transferenciaRepository,
            IIdempotenciaRepository idempotenciaRepository,
            IEventPublisher eventPublisher)
        {
            _idempotenciaRepository = idempotenciaRepository;
            _transferenciaRepository = transferenciaRepository;
            _eventPublisher = eventPublisher;
        }       

        public async Task EfetuarTransferenciaAsync(Guid idRequisicao, Guid contaOrigemId, 
            Guid contaDestinoId, decimal valor, string senha)
        {
            var idemp = await _idempotenciaRepository.ObterAsync(idRequisicao);
            if (idemp != null)
                return;

            var evento = new EfetuarTransferenciaEvent
            {
                IdRequisicao = idRequisicao,
                ContaCorrenteIdOrigem = contaOrigemId,
                ContaCorrenteIdDestino = contaDestinoId,
                Valor = valor,
                Data = DateTime.UtcNow,
                Senha = senha
            };

            await _eventPublisher.PublishAsync(evento);
        }

        public async Task ProcessarAsync(TransferenciaValidadaEvent evento)
        {
            if (evento.Valor <= 0)
                throw new InvalidOperationException("INVALID_VALUE");

            if (evento.message != string.Empty)
                throw new InvalidOperationException(evento.message);

            var transferencia = new Entities.Transferencia(
                evento.ContaCorrenteIdOrigem,
                evento.ContaCorrenteIdDestino,
                evento.Valor,
                evento.IdRequisicao
            );

            await _transferenciaRepository.AdicionarAsync(transferencia);

            var chaveIdempotencia = evento.IdRequisicao;
            var requisicaoJson = JsonSerializer.Serialize(evento);
            var resultadoJson = JsonSerializer.Serialize(transferencia);

            var idemp = new Idempotencia(chaveIdempotencia, requisicaoJson, resultadoJson);
            await _idempotenciaRepository.RegistrarAsync(idemp);
        }        
    }
}