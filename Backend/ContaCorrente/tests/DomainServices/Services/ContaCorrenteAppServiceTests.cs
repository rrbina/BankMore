using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services;
using DomainServices.Services.Interfaces;
using BankMore.Events.Utils;
using CoreDomain.ValueObjects;

namespace UnitTests.DomainServices.Services
{
    public class ContaCorrenteAppServiceTests
    {
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
        private readonly Mock<IContaCorrenteRepository> _contaRepositoryMock;
        private readonly Mock<ISegurancaService> _segurancaServiceMock;
        private readonly ContaCorrenteAppService _service;

        public ContaCorrenteAppServiceTests()
        {
            _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            _contaRepositoryMock = new Mock<IContaCorrenteRepository>();
            _segurancaServiceMock = new Mock<ISegurancaService>();

            _service = new ContaCorrenteAppService(
                _usuarioRepositoryMock.Object,
                _contaRepositoryMock.Object,
                _segurancaServiceMock.Object
            );
        }

        [Fact]
        public async Task CadastrarAsync_UsuarioJaExiste_DeveLancarExcecao()
        {
            var cpf = "12345678901";
            _usuarioRepositoryMock
                .Setup(r => r.ObterPorCpfAsync(cpf))
                .ReturnsAsync((Usuario)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CadastrarAsync("João", "Rua 1", cpf, "senha"));
        }

        [Fact]
        public async Task CadastrarAsync_ComDadosValidos_DeveCadastrarUsuarioEConta()
        {
            var usuario = new Usuario(new CPF("52998224725"), "Rua 1", "João");
            _usuarioRepositoryMock
                .Setup(r => r.ObterPorCpfAsync(It.IsAny<string>()))
                .ReturnsAsync(usuario);

            _usuarioRepositoryMock
                .Setup(r => r.AdicionarAsync(usuario))
                .Returns(Task.CompletedTask);

            _contaRepositoryMock
                .Setup(r => r.AdicionarAsync(It.IsAny<ContaCorrente>()))
                .Returns(Task.CompletedTask);

            var resultado = await _service.CadastrarAsync("João", "Rua 1", "52998224725", "senha");

            Assert.Equal(usuario.Id, resultado);
        }

        [Fact]
        public async Task InativarContaAsync_ContaNaoExiste_DeveLancarExcecao()
        {
            var contaId = Guid.NewGuid();

            _segurancaServiceMock
                .Setup(s => s.ExisteConta(contaId))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.InativarContaAsync(contaId, "senha"));
        }

        [Fact]
        public async Task InativarContaAsync_SenhaInvalida_DeveLancarExcecao()
        {
            var contaId = Guid.NewGuid();
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _segurancaServiceMock
                .Setup(s => s.ExisteConta(contaId))
                .ReturnsAsync(true);

            _contaRepositoryMock
                .Setup(r => r.ObterPorIdAsync(contaId))
                .ReturnsAsync(conta);

            _segurancaServiceMock
                .Setup(s => s.ValidaSenha("senha", conta.Salt, conta.SenhaHash))
                .Returns(false);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.InativarContaAsync(contaId, "senha"));
        }

        [Fact]
        public async Task InativarContaAsync_SenhaValida_DeveInativarConta()
        {
            var contaId = Guid.NewGuid();
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            _segurancaServiceMock
                .Setup(s => s.ExisteConta(contaId))
                .ReturnsAsync(true);

            _contaRepositoryMock
                .Setup(r => r.ObterPorIdAsync(contaId))
                .ReturnsAsync(conta);

            _segurancaServiceMock
                .Setup(s => s.ValidaSenha("senha", conta.Salt, conta.SenhaHash))
                .Returns(true);

            _contaRepositoryMock
                .Setup(r => r.AtualizarAsync(conta))
                .Returns(Task.CompletedTask);

            await _service.InativarContaAsync(contaId, "senha");

            Assert.False(conta.Ativo);
        }
    }
}