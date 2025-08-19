using BankMore.Events.Utils;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using CoreDomain.ValueObjects;
using DomainServices.Services.Interfaces;

namespace DomainServices.Services
{
    public class ContaCorrenteAppService : IContaCorrenteAppService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IContaCorrenteRepository _contaRepository;
        private readonly ISegurancaService _segurancaService;

        public ContaCorrenteAppService(
            IUsuarioRepository usuarioRepository,
            IContaCorrenteRepository contaRepository,
            ISegurancaService segurancaService)
        {
            _usuarioRepository = usuarioRepository;
            _contaRepository = contaRepository;
            _segurancaService = segurancaService;
        }

        public async Task<Guid> CadastrarAsync(string nome, string endereco, string cpf, string senha)
        {
            var usuario = await _usuarioRepository.ObterPorCpfAsync(cpf);
            if (usuario == null)
                throw new InvalidOperationException("USER_EXISTS");

            var salt = SHA256Utility.GerarSalt();
            var hash = SHA256Utility.CalcularHash(senha, salt);
            
            var conta = new ContaCorrente(usuario.Id, hash, salt);

            await _usuarioRepository.AdicionarAsync(usuario);
            await _contaRepository.AdicionarAsync(conta);

            return usuario.Id;
        }

        public async Task InativarContaAsync(Guid contaId, string senha)
        {
            var existeConta = await _segurancaService.ExisteConta(contaId);

            if (!existeConta)
                throw new InvalidOperationException("INVALID_ACCOUNT");

            var conta = await _contaRepository.ObterPorIdAsync(contaId);

            var senhaValida = _segurancaService.ValidaSenha(senha,conta.Salt,conta.SenhaHash);

            if (!senhaValida)
                throw new InvalidOperationException("USER_UNAUTHORIZED");

            conta.Inativar();

            await _contaRepository.AtualizarAsync(conta);
        }
    }
}