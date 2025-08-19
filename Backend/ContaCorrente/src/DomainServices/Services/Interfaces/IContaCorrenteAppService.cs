using System.Threading.Tasks;

namespace DomainServices.Services.Interfaces
{
    public interface IContaCorrenteAppService
    {
        Task<Guid> CadastrarAsync(string nome, string endereco, string cpf, string senha);
        Task InativarContaAsync(Guid contaId, string senha);
    }
}