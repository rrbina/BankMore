using System.Threading.Tasks;

namespace DomainServices.Services.Interfaces
{
    public interface IIdempotenciaAppService
    {
        Task RegistrarAsync(Guid chave, string requisicao, string resultado);
    }
}