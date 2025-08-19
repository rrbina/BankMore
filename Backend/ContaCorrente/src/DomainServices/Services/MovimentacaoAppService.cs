using System;
using System.Text.Json;
using System.Threading.Tasks;
using BankMore.Events.MessageBus;
using BankMore.Events.Transferencia;
using CoreDomain.Entities;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services.Interfaces;

namespace DomainServices.Services
{
    public class MovimentacaoAppService : IMovimentacaoAppService
    {
        private readonly IContaCorrenteRepository _contaRepo;
        private readonly IMovimentoRepository _movRepo;
        private readonly IIdempotenciaRepository _idempRepo;
        private readonly ISegurancaService _segurancaService;
        private readonly ISaldoService _saldoService;

        public MovimentacaoAppService(
            IContaCorrenteRepository contaRepo,
            IMovimentoRepository movRepo,
            ISegurancaService segurancaService,
            IIdempotenciaRepository idempRepo,
            ISaldoService saldoService)
        {
            _contaRepo = contaRepo;
            _movRepo = movRepo;
            _idempRepo = idempRepo;
            _segurancaService = segurancaService;
            _saldoService = _saldoService;
        }

        public async Task MovimentarAsync(Guid idRequisicao, Guid usuarioId, Guid? contaDestinoId, 
            TipoMovimento tipo, decimal valor, string senha)
        {
            var idempot = await _idempRepo.ObterAsync(idRequisicao);
            if (idempot != null)
                return;

            Guid idContaDestino = contaDestinoId ?? Guid.Empty;

            ContaCorrente? contaOrigem = await _contaRepo.ObterPorUsuarioIdAsync(usuarioId);
            ContaCorrente? contaDestino = await _contaRepo.ObterPorIdAsync(idContaDestino);

            if (contaOrigem is null)
                throw new InvalidOperationException("INVALID_ORIGIN_ACCOUNT");

            if (!contaOrigem.Ativo)
                throw new InvalidOperationException("INACTIVE_DESTINATION_ACCOUNT");

            if (contaDestino is null)
                throw new InvalidOperationException("INVALID_DESTINATION_ACCOUNT");

            if (!contaDestino.Ativo)
                throw new InvalidOperationException("INACTIVE_DESTINATION_ACCOUNT");

            if (valor <= 0)
                throw new InvalidOperationException("INVALID_VALUE");

            var senhaValida = _segurancaService.ValidaSenha(senha,contaOrigem.Salt,contaOrigem.SenhaHash);
            if(!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            if (contaOrigem == contaDestino && tipo == TipoMovimento.Credito)
                throw new InvalidOperationException("INVALID_TYPE");            

            var chaveIdempotencia = idRequisicao;

            var saldo = await _saldoService.ObterPorContaCorrenteIdAsync(contaOrigem.Id, senha);
            if (saldo is null)
            {
                var newSaldo = new Saldo();

                newSaldo.Id = Guid.NewGuid();
                newSaldo.ContaCorrenteId = contaOrigem.Id;
                newSaldo.UsuarioId = contaOrigem.UsuarioId;

                await _saldoService.AdicionarAsync(newSaldo, senha);
            }

            if(tipo == TipoMovimento.Credito)            
                saldo.Credito += valor;
            else
                 saldo.Debito -= valor;                
            
            await _saldoService.AtualizarAsync(saldo, senha);

            var movimento = new Movimento(idContaDestino, valor, tipo, idRequisicao);
            await _movRepo.AdicionarAsync(movimento);

            var requisicaoJson = JsonSerializer.Serialize(new { idRequisicao, usuarioId, contaDestinoId, tipo, valor });
            var resultadoJson = JsonSerializer.Serialize(movimento);

            var idemp = new Idempotencia(chaveIdempotencia, requisicaoJson, resultadoJson);
            await _idempRepo.RegistrarAsync(idemp);            
        }
    }
}