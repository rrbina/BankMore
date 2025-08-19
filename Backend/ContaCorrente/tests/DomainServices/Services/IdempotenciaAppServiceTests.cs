using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services;

namespace UnitTests.DomainServices.Services
{
    public class IdempotenciaAppServiceTests
    {
        private readonly Mock<IIdempotenciaRepository> _idempotenciaRepositoryMock;
        private readonly IdempotenciaAppService _service;

        public IdempotenciaAppServiceTests()
        {
            _idempotenciaRepositoryMock = new Mock<IIdempotenciaRepository>();
            _service = new IdempotenciaAppService(_idempotenciaRepositoryMock.Object);
        }

        [Fact]
        public async Task RegistrarAsync_ChaveJaExiste_DeveRetornarSemRegistrar()
        {
            var chave = Guid.NewGuid();

            _idempotenciaRepositoryMock
                .Setup(r => r.ExisteAsync(chave))
                .ReturnsAsync(true);

            await _service.RegistrarAsync(chave, "req", "res");

            _idempotenciaRepositoryMock
                .Verify(r => r.RegistrarAsync(It.IsAny<Idempotencia>()), Times.Never);
        }

        [Fact]
        public async Task RegistrarAsync_ChaveNaoExiste_DeveRegistrar()
        {
            var chave = Guid.NewGuid();
            var requisicao = "req";
            var resultado = "res";

            _idempotenciaRepositoryMock
                .Setup(r => r.ExisteAsync(chave))
                .ReturnsAsync(false);

            _idempotenciaRepositoryMock
                .Setup(r => r.RegistrarAsync(It.IsAny<Idempotencia>()))
                .Returns(Task.CompletedTask);

            await _service.RegistrarAsync(chave, requisicao, resultado);

            _idempotenciaRepositoryMock
                .Verify(r => r.RegistrarAsync(It.Is<Idempotencia>(
                    i => i.Chave == chave && i.Requisicao == requisicao && i.Resultado == resultado
                )), Times.Once);
        }
    }
}