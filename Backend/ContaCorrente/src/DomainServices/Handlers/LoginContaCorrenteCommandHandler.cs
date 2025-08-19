using System;
using System.Threading;
using System.Threading.Tasks;
using BankMore.Events.Exceptions;
using BankMore.Events.Utils;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers
{
    public class LoginContaCorrenteCommandHandler : IRequestHandler<LoginContaCorrenteCommand, string>
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IJwtService _jwtService;
        private readonly IContaCorrenteRepository _contaCorrenteRepository;

        public LoginContaCorrenteCommandHandler(
            IUsuarioRepository usuarioRepository,
            IContaCorrenteRepository contaCorrenteRepository,
            ISegurancaService segurancaService,
            IJwtService jwtService)
        {
            _usuarioRepository = usuarioRepository;
            _contaCorrenteRepository = contaCorrenteRepository;
            _jwtService = jwtService;
        }

        public async Task<string> Handle(LoginContaCorrenteCommand request, CancellationToken cancellationToken)
        {
            CoreDomain.Entities.Usuario usuario;
            if (!string.IsNullOrWhiteSpace(request.Cpf))
            {
                usuario = await _usuarioRepository.ObterPorCpfAsync(request.Cpf);
            }
            else
            {
                var conta = await _contaCorrenteRepository.ObterPorNumeroAsync(request.NumeroConta);
                usuario = await _usuarioRepository.ObterPorCpfAsync(conta.Usuario.Cpf);
            }           

            if (usuario is null)
                throw new BankMoreException("USER_UNAUTHORIZED");

            if (!usuario.ContaCorrente.Ativo || usuario.ContaCorrente == null || !usuario.ContaCorrente.Ativo)
                throw new BankMoreException("INACTIVE_ACCOUNT");

            var hash = SHA256Utility.CalcularHash(request.Senha, usuario.ContaCorrente.Salt);
            if (usuario.ContaCorrente.SenhaHash != hash)
                throw new BankMoreException("USER_UNAUTHORIZED");

            var contaId = usuario.ContaCorrente.Id;
            return _jwtService.GerarToken(contaId);
        }
    }
}