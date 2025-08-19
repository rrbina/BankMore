using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Commands;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;
using BankMore.Events.Exceptions;
using BankMore.Events.Utils;
using CoreDomain.ValueObjects;

namespace DomainServices.Tests.Handlers
{
    public class LoginContaCorrenteCommandHandlerTests
    {
        private readonly string _senha = "senha123";
        private readonly string _salt;
        private readonly string _hash;

        public LoginContaCorrenteCommandHandlerTests()
        {
            _salt = SHA256Utility.GerarSalt();
            _hash = SHA256Utility.CalcularHash(_senha, _salt);
        }

        [Fact]
        public async Task Handle_LoginPorCpf_Sucesso_DeveRetornarToken()
        {
            var usuario = CriarUsuarioComConta(true);

            var usuarioRepo = new Mock<IUsuarioRepository>();
            usuarioRepo.Setup(r => r.ObterPorCpfAsync(usuario.Cpf)).ReturnsAsync(usuario);

            var contaRepo = new Mock<IContaCorrenteRepository>();

            var jwtService = new Mock<IJwtService>();
            jwtService.Setup(j => j.GerarToken(usuario.ContaCorrente.Id)).Returns("token123");

            var command = new LoginContaCorrenteCommand
            {
                Cpf = usuario.Cpf,
                Senha = _senha
            };

            var handler = new LoginContaCorrenteCommandHandler(
                usuarioRepo.Object,
                contaRepo.Object,
                null!,
                jwtService.Object
            );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("token123", result);
        }

        [Fact]
        public async Task Handle_LoginPorNumeroConta_Sucesso_DeveRetornarToken()
        {
            var usuario = CriarUsuarioComConta(true);

            var conta = usuario.ContaCorrente;
            conta.Usuario = usuario;

            var usuarioRepo = new Mock<IUsuarioRepository>();
            usuarioRepo.Setup(r => r.ObterPorCpfAsync(usuario.Cpf)).ReturnsAsync(usuario);

            var contaRepo = new Mock<IContaCorrenteRepository>();
            contaRepo.Setup(r => r.ObterPorNumeroAsync(conta.Numero)).ReturnsAsync(conta);

            var jwtService = new Mock<IJwtService>();
            jwtService.Setup(j => j.GerarToken(conta.Id)).Returns("token456");

            var command = new LoginContaCorrenteCommand
            {
                NumeroConta = conta.Numero,
                Senha = _senha
            };

            var handler = new LoginContaCorrenteCommandHandler(
                usuarioRepo.Object,
                contaRepo.Object,
                null!,
                jwtService.Object
            );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal("token456", result);
        }

        [Fact]
        public async Task Handle_UsuarioNaoEncontrado_DeveLancarExcecao()
        {
            var usuarioRepo = new Mock<IUsuarioRepository>();
            usuarioRepo.Setup(r => r.ObterPorCpfAsync(It.IsAny<string>())).ReturnsAsync((CoreDomain.Entities.Usuario)null!);

            var contaRepo = new Mock<IContaCorrenteRepository>();
            var jwtService = new Mock<IJwtService>();

            var command = new LoginContaCorrenteCommand
            {
                Cpf = "12345678900",
                Senha = _senha
            };

            var handler = new LoginContaCorrenteCommandHandler(
                usuarioRepo.Object,
                contaRepo.Object,
                null!,
                jwtService.Object
            );

            await Assert.ThrowsAsync<BankMoreException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ContaInativa_DeveLancarExcecao()
        {
            var usuario = CriarUsuarioComConta(false);

            var usuarioRepo = new Mock<IUsuarioRepository>();
            usuarioRepo.Setup(r => r.ObterPorCpfAsync(usuario.Cpf)).ReturnsAsync(usuario);

            var contaRepo = new Mock<IContaCorrenteRepository>();
            var jwtService = new Mock<IJwtService>();

            var command = new LoginContaCorrenteCommand
            {
                Cpf = usuario.Cpf,
                Senha = _senha
            };

            var handler = new LoginContaCorrenteCommandHandler(
                usuarioRepo.Object,
                contaRepo.Object,
                null!,
                jwtService.Object
            );

            await Assert.ThrowsAsync<BankMoreException>(() => handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SenhaIncorreta_DeveLancarExcecao()
        {
            var usuario = CriarUsuarioComConta(true);
            usuario.ContaCorrente.SenhaHash = "hashErrado";

            var usuarioRepo = new Mock<IUsuarioRepository>();
            usuarioRepo.Setup(r => r.ObterPorCpfAsync(usuario.Cpf)).ReturnsAsync(usuario);

            var contaRepo = new Mock<IContaCorrenteRepository>();
            var jwtService = new Mock<IJwtService>();

            var command = new LoginContaCorrenteCommand
            {
                Cpf = usuario.Cpf,
                Senha = _senha
            };

            var handler = new LoginContaCorrenteCommandHandler(
                usuarioRepo.Object,
                contaRepo.Object,
                null!,
                jwtService.Object
            );

            await Assert.ThrowsAsync<BankMoreException>(() => handler.Handle(command, CancellationToken.None));
        }

        private CoreDomain.Entities.Usuario CriarUsuarioComConta(bool contaAtiva)
        {
            var conta = new ContaCorrente(Guid.NewGuid(), _hash, _salt)
            {
                Id = Guid.NewGuid(),
                Numero = "000111222",
                Ativo = contaAtiva
            };

            return new CoreDomain.Entities.Usuario
            {
                Cpf = new CPF("12345678909"),
                ContaCorrente = conta
            };
        }
    }
}