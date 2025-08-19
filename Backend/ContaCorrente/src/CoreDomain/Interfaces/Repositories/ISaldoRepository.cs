using CoreDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreDomain.Interfaces.Repositories
{
    public interface ISaldoRepository
    {
        Task<Saldo?> ObterPorIdAsync(Guid id);
        Task<Saldo?> ObterPorUsuarioIdAsync(Guid usuarioId);
        Task<Saldo?> ObterPorContaCorrenteIdAsync(Guid contaCorrenteId);
        Task AdicionarAsync(Saldo saldo);
        Task AtualizarAsync(Saldo saldo);
        Task RemoverAsync(Saldo saldo);
    }
}
