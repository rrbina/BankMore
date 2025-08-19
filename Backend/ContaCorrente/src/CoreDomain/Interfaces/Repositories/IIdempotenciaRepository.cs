using System.Threading.Tasks;
using CoreDomain.Entities;

namespace CoreDomain.Interfaces.Repositories
{
    public interface IIdempotenciaRepository
    {
        Task<bool> ExisteAsync(Guid chave);
        Task<Idempotencia?> ObterAsync(Guid chave);
        Task RegistrarAsync(Idempotencia idempotencia);
    }
}