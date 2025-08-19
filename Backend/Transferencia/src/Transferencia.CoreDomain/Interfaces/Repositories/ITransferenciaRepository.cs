using System;
using System.Threading.Tasks;
using Transferencia.CoreDomain.Entities;
using Entities = Transferencia.CoreDomain.Entities;

namespace Transferencia.CoreDomain.Interfaces.Repositories
{
    public interface ITransferenciaRepository
    {
        Task AdicionarAsync(Entities.Transferencia transferencia);
        Task<Entities.Transferencia?> ObterPorIdAsync(Guid idTransferencia);
    }
}