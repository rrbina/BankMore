using System;
using System.Threading;
using System.Threading.Tasks;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Commands.Usuario;
using MediatR;
using CoreDomain.ValueObjects;

namespace DomainServices.Handlers
{
    public class AtualizarUsuarioCommandHandler : IRequestHandler<AtualizarUsuarioCommand, Guid>
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AtualizarUsuarioCommandHandler(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Guid> Handle(AtualizarUsuarioCommand request, CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepository.ObterPorIdAsync(request.UsuarioId);

            if (usuario == null)
                throw new InvalidOperationException("INVALID_ACCOUNT");

            var cpf = new CPF(request.Cpf);

            usuario.Nome = request.Nome;
            usuario.Endereco = request.Endereco;
            usuario.Cpf = cpf;

            await _usuarioRepository.AtualizarAsync(usuario);

            return usuario.Id;
        }
    }
}