using CoreDomain.Interfaces.Repositories;
using CoreDomain.ValueObjects;
using DomainServices.Services.Interfaces;

namespace DomainServices.Services
{
    public class UsuarioAppService : IUsuarioAppService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioAppService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public async Task<Guid> CadastrarAsync(string nome, string endereco, string cpf)
        {
            var _cpf = new CPF(cpf);

            var usu = await _usuarioRepository.ObterPorCpfAsync(_cpf);
            if (usu != null)
                throw new Exception("REPEATED_CPF");

            var usuario = new CoreDomain.Entities.Usuario(_cpf, endereco, nome);

            await _usuarioRepository.AdicionarAsync(usuario);

            return usuario.Id;
        }

        public async Task<Guid> AtualizarAsync(string nome, string endereco, string cpf)
        {
            var _cpf = new CPF(cpf);

            var usu = await _usuarioRepository.ObterPorCpfAsync(_cpf);
            if (usu != null)
                throw new Exception("INVALID_DOCUMENT");

            var usuario = new CoreDomain.Entities.Usuario(_cpf, endereco, nome);

            await _usuarioRepository.AdicionarAsync(usuario);

            return usuario.Id;
        }

    }
}
