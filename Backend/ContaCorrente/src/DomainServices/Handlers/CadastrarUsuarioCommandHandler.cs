using DomainServices.Commands.Usuario;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers
{
    public class CadastrarUsuarioCommandHandler : IRequestHandler<CadastrarUsuarioCommand, Guid>
    {
        private readonly IUsuarioAppService _usuarioService;        

        public CadastrarUsuarioCommandHandler(
            IUsuarioAppService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public async Task<Guid> Handle(CadastrarUsuarioCommand command, CancellationToken cancellationToken)
        {
            return await _usuarioService.CadastrarAsync(command.Nome, command.Endereco, command.Cpf);
        }
    }
}
