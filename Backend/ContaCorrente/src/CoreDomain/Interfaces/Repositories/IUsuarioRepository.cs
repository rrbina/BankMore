using System;
using System.Threading.Tasks;
using CoreDomain.Entities;

namespace CoreDomain.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task AdicionarAsync(Usuario usuario);
        Task<Usuario> ObterPorCpfAsync(string cpf);
        Task<Usuario> ObterPorIdAsync(Guid id);
        Task AtualizarAsync(Usuario usuario);
    }
}