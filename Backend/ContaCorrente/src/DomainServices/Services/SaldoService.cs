using CoreDomain.Entities;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services.Interfaces;
using System.Text.Json;

namespace DomainServices.Services
{
    public class SaldoService : ISaldoService
    {
        private readonly ISaldoRepository _saldoRepository;
        private readonly ISegurancaService _segurancaService;
        private readonly IContaCorrenteRepository _contaRepository;
        private readonly IIdempotenciaRepository _idempotenciaRepository;

        public SaldoService(ISaldoRepository saldoRepository,
            IIdempotenciaRepository idempotenciaRepository,
            ISegurancaService segurancaService)
        {
            _saldoRepository = saldoRepository;
            _segurancaService = segurancaService;
            _idempotenciaRepository = idempotenciaRepository;
        }

        public async Task<Saldo?> ObterPorIdAsync(Guid id, string senha)
        {
            var saldo = await _saldoRepository.ObterPorIdAsync(id);
            if (saldo is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var contaCorrenteId = saldo.ContaCorrenteId;

            var conta = await _contaRepository.ObterPorIdAsync(contaCorrenteId);
            if (conta is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var senhaValida = _segurancaService.ValidaSenha(senha, conta.Salt, conta.SenhaHash);
            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            if (saldo is null)
            {
                var newSaldo = new Saldo();

                newSaldo.Id = Guid.NewGuid();
                newSaldo.ContaCorrenteId = conta.Id;
                newSaldo.UsuarioId = conta.UsuarioId;

                await _saldoRepository.AdicionarAsync(newSaldo);
            }

            return saldo;
        }

        public async Task<Saldo> ObterPorUsuarioIdAsync(Guid usuarioId, string senha)
        {
            var conta = await _contaRepository.ObterPorUsuarioIdAsync(usuarioId);
            if (conta is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var senhaValida = _segurancaService.ValidaSenha(senha, conta.Salt, conta.SenhaHash);
            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");
            
            var saldo = await _saldoRepository.ObterPorUsuarioIdAsync(usuarioId);

            if (saldo is null)
            {
                var newSaldo = new Saldo();

                newSaldo.Id = Guid.NewGuid();
                newSaldo.ContaCorrenteId = conta.Id;
                newSaldo.UsuarioId = conta.UsuarioId;

                await _saldoRepository.AdicionarAsync(newSaldo);
            }

            return saldo;
        }

        public async Task<Saldo> ObterPorContaCorrenteIdAsync(Guid contaCorrenteId, string senha)
        {
            var conta = await _contaRepository.ObterPorIdAsync(contaCorrenteId);
            if (conta is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var senhaValida = _segurancaService.ValidaSenha(senha, conta.Salt, conta.SenhaHash);
            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var saldo = await _saldoRepository.ObterPorContaCorrenteIdAsync(contaCorrenteId);

            if (saldo is null)
            {
                var newSaldo = new Saldo();

                newSaldo.Id = Guid.NewGuid();
                newSaldo.ContaCorrenteId = conta.Id;
                newSaldo.UsuarioId = conta.UsuarioId;

                await _saldoRepository.AdicionarAsync(newSaldo);
            }

            return saldo;
        }

        public async Task AdicionarAsync(Saldo saldo, string senha)
        {
            var conta = await _contaRepository.ObterPorIdAsync(saldo.ContaCorrenteId);
            if (conta is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var senhaValida = _segurancaService.ValidaSenha(senha, conta.Salt, conta.SenhaHash);
            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            await _saldoRepository.AdicionarAsync(saldo);
        }

        public async Task AtualizarAsync(Saldo saldo, string senha)
        {
            var conta = await _contaRepository.ObterPorIdAsync(saldo.ContaCorrenteId);
            if (conta is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var senhaValida = _segurancaService.ValidaSenha(senha, conta.Salt, conta.SenhaHash);
            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            await _saldoRepository.AtualizarAsync(saldo);
        }

        public async Task RemoverAsync(Saldo saldo, string senha)
        {
            var conta = await _contaRepository.ObterPorIdAsync(saldo.ContaCorrenteId);
            if (conta is null)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            var senhaValida = _segurancaService.ValidaSenha(senha, conta.Salt, conta.SenhaHash);
            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            await _saldoRepository.RemoverAsync(saldo);
        }
        public async Task EstornarAsync(Guid idRequisicao, Guid conta,
            decimal valor, TipoMovimento tipoMovimento)
        {
            var saldo = await _saldoRepository.ObterPorContaCorrenteIdAsync(conta);
            
            if (tipoMovimento == TipoMovimento.Credito)
                saldo.Credito += valor;
            else
                saldo.Debito -= valor;

            await _saldoRepository.AtualizarAsync(saldo);

            var requisicaoJson = JsonSerializer.Serialize(new { idRequisicao, tipoMovimento });
            var resultadoJson = JsonSerializer.Serialize(new
            {
                conta,
                valor,
                TipoMovimento = TipoMovimento.Extorno
            });

            var idempNovo = new Idempotencia(idRequisicao, requisicaoJson, resultadoJson);
            await _idempotenciaRepository.RegistrarAsync(idempNovo);
        }
    }
}
