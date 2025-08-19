using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services;

namespace UnitTests.DomainServices.Services
{
    public class SegurancaServiceTests
    {
        private readonly Mock<IContaCorrenteRepository> _contaRepoMock;
        private readonly SegurancaService _service;

        public SegurancaServiceTests()
        {
            _contaRepoMock = new Mock<IContaCorrenteRepository>();
            _service = new SegurancaService(_contaRepoMock.Object);
        }

        [Fact]
        public async Task ExisteConta_ContaExiste_DeveRetornarTrue()
        {
            _contaRepoMock
                .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new ContaCorrente(Guid.NewGuid(), "hash", "salt"));

            var result = await _service.ExisteConta(Guid.NewGuid());

            Assert.True(result);
        }

        [Fact]
        public async Task ExisteConta_ContaNaoExiste_DeveRetornarFalse()
        {
            _contaRepoMock
                .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((ContaCorrente)null);

            var result = await _service.ExisteConta(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void ValidaSenha_SenhaIncorreta_DeveRetornarTrue()
        {
            var senha = "1234";
            var salt = "salt";
            var hashErrado = "hashErrado";

            var result = _service.ValidaSenha(senha, salt, hashErrado);

            Assert.True(result);
        }

        [Fact]
        public void ValidaSenha_SenhaCorreta_DeveRetornarFalse()
        {
            var senha = "1234";
            var salt = "salt";
            var hash = BankMore.Events.Utils.SHA256Utility.CalcularHash(senha, salt);

            var result = _service.ValidaSenha(senha, salt, hash);

            Assert.False(result);
        }
    }
}