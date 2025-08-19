using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoreDomain.Entities;

namespace CoreDomain.Interfaces.Repositories
{
    public interface IMovimentoRepository
    {
        Task AdicionarAsync(Movimento movimento);
        Task<IEnumerable<Movimento>> ObterPorContaIdAsync(Guid contaCorrenteId);
        Task<bool> ExisteMovimentoComRequisicaoAsync(Guid contaCorrenteId, Guid idRequisicao);
        Task<decimal> CalcularSaldoAsync(Guid contaCorrenteId);
    }
}