using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transferencia.CoreDomain.Entities;

namespace Transferencia.CoreDomain.Interfaces.Repositories
{
    public interface IIdempotenciaRepository
    {
        Task<bool> ExisteAsync(Guid chave);
        Task<Idempotencia?> ObterAsync(Guid chave);
        Task RegistrarAsync(Idempotencia idempotencia);
    }
}
