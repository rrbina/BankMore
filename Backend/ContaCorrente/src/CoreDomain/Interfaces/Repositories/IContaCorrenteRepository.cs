using System;
using System.Threading.Tasks;
using CoreDomain.Entities;

namespace CoreDomain.Interfaces.Repositories
{
    public interface IContaCorrenteRepository
    {
        Task<ContaCorrente?> ObterPorIdAsync(Guid id);
        Task<ContaCorrente?> ObterPorNumeroAsync(string numero);
        Task<ContaCorrente?> ObterPorCpfAsync(string cpf);
        Task AdicionarAsync(ContaCorrente conta);
        Task AtualizarAsync(ContaCorrente conta);

        Task<ContaCorrente?> ObterPorUsuarioIdAsync(Guid usuarioId);
    }
}