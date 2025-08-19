using CoreDomain.Entities;
using CoreDomain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainServices.Services.Interfaces
{
    public interface ISaldoService
    {
        Task<Saldo> ObterPorIdAsync(Guid id, string senha);
        Task<Saldo> ObterPorUsuarioIdAsync(Guid usuarioId, string senha);
        Task<Saldo> ObterPorContaCorrenteIdAsync(Guid contaCorrenteId, string senha);
        Task AdicionarAsync(Saldo saldo, string senha);
        Task AtualizarAsync(Saldo saldo, string senha);
        Task RemoverAsync(Saldo saldo, string senha);
        Task EstornarAsync(Guid idRequisicao, Guid conta,
            decimal valor, TipoMovimento tipoMovimento);
    }
}
