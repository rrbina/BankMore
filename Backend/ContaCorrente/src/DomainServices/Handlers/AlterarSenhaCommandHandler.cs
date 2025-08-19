using System.Threading;
using System.Threading.Tasks;
using BankMore.Events.Exceptions;
using BankMore.Events.Utils;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Commands.Usuario;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers.Usuario
{
    public class AlterarSenhaCommandHandler : IRequestHandler<AlterarSenhaCommand>
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AlterarSenhaCommandHandler(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Unit> Handle(AlterarSenhaCommand command, CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepository.ObterPorIdAsync(command.ContaId)
                          ?? throw new BankMoreException("INVALID_ACCOUNT");

            var hash = SHA256Utility.CalcularHash(command.SenhaAtual, usuario.ContaCorrente.Salt);
            if (usuario.ContaCorrente.SenhaHash != hash)
                throw new BankMoreException("USER_UNAUTHORIZED");

            var novoSalt = SHA256Utility.GerarSalt();
            var novaHash = SHA256Utility.CalcularHash(command.NovaSenha, novoSalt);

            usuario.ContaCorrente.AtualizarSenha(novaHash, novoSalt);
            await _usuarioRepository.AtualizarAsync(usuario);

            return Unit.Value;
        }
    }
}