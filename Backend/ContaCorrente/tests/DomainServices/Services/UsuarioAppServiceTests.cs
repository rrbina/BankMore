using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services;
using CoreDomain.Entities;
using CoreDomain.ValueObjects;

namespace UnitTests.DomainServices.Services
{
    public class UsuarioAppServiceTests
    {
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock;
        private readonly UsuarioAppService _service;

        public UsuarioAppServiceTests()
        {
            _usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            _service = new UsuarioAppService(_usuarioRepositoryMock.Object);
        }

        [Fact]
        public async Task CadastrarAsync_CpfJaExiste_DeveLancarExcecao()
        {
            var cpf = new CPF("52998224725");
            var usuario = new Usuario(cpf, "Endereço", "João");

            _usuarioRepositoryMock.Setup(r => r.ObterPorCpfAsync(cpf)).ReturnsAsync(usuario);

            await Assert.ThrowsAsync<Exception>(() =>
                _service.CadastrarAsync("João", "Endereço", cpf));
        }

        [Fact]
        public async Task CadastrarAsync_CpfNovo_DeveCadastrar()
        {
            var cpf = new CPF("52998224725");

            _usuarioRepositoryMock.Setup(r => r.ObterPorCpfAsync(cpf)).ReturnsAsync((Usuario)null);
            _usuarioRepositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<Usuario>())).Returns(Task.CompletedTask);

            var id = await _service.CadastrarAsync("João", "Endereço", cpf);

            Assert.NotEqual(Guid.Empty, id);
        }

        [Fact]
        public async Task AtualizarAsync_CpfJaExiste_DeveLancarExcecao()
        {
            var cpf = new CPF("52998224725");
            var usuario = new Usuario(cpf, "Endereço", "João");

            _usuarioRepositoryMock.Setup(r => r.ObterPorCpfAsync(cpf)).ReturnsAsync(usuario);

            await Assert.ThrowsAsync<Exception>(() =>
                _service.AtualizarAsync("João", "Endereço", cpf));
        }

        [Fact]
        public async Task AtualizarAsync_CpfNovo_DeveCadastrar()
        {
            var cpf = new CPF("52998224725");

            _usuarioRepositoryMock.Setup(r => r.ObterPorCpfAsync(cpf)).ReturnsAsync((Usuario)null);
            _usuarioRepositoryMock.Setup(r => r.AdicionarAsync(It.IsAny<Usuario>())).Returns(Task.CompletedTask);

            var id = await _service.AtualizarAsync("João", "Endereço", cpf);

            Assert.NotEqual(Guid.Empty, id);
        }
    }
}