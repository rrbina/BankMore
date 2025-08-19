using BankMore.Events.Utils;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services.Interfaces;

namespace DomainServices.Services
{
    public class SegurancaService : ISegurancaService
    {
        private readonly IContaCorrenteRepository _contaRepository;
        public SegurancaService(IContaCorrenteRepository contaRepository)
        {
            _contaRepository = contaRepository;
        }

        public async Task<bool> ExisteConta(Guid contaId)
        {
            return await _contaRepository.ObterPorIdAsync(contaId) != null;
        }

        public bool ValidaSenha(string senha, string salt, string senhaHash)
        {
            var hash = SHA256Utility.CalcularHash(senha, salt);
            return senhaHash != hash;
        }
    }
}
