using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using DomainServices.Handlers;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;
using CoreDomain.Entities;
using CoreDomain.Enums;

namespace DomainServices.Tests.Handlers
{
    public class DepositarCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ComSaldoExistente_DeveIncrementarCreditoEAtualizar()
        {
            var saldo = new Saldo
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Credito = 0
            };

            var serviceMock = new Mock<ISaldoService>();
            serviceMock.Setup(s => s.ObterPorContaCorrenteIdAsync(saldo.ContaCorrenteId, "senha"))
                .ReturnsAsync(saldo);
            serviceMock.Setup(s => s.AtualizarAsync(saldo, "senha"))
                .Returns(Task.CompletedTask);

            var handler = new DepositarCommandHandler(serviceMock.Object);

            var command = new DepositarCommand
            {
                ContaId = saldo.ContaCorrenteId,
                UsuarioId = saldo.UsuarioId,
                Valor = 200,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(200, result.Credito);
            serviceMock.Verify(s => s.AtualizarAsync(saldo, "senha"), Times.Once);
        }

        [Fact]
        public async Task Handle_ComSaldoInexistente_DeveCriarAdicionarEAtualizar()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();

            Saldo? saldoCriado = null;

            var serviceMock = new Mock<ISaldoService>();
            serviceMock.Setup(s => s.ObterPorContaCorrenteIdAsync(contaId, "senha"))
                .ReturnsAsync((Saldo)null);
            serviceMock.Setup(s => s.AdicionarAsync(It.IsAny<Saldo>(), "senha"))
                .Callback<Saldo, string>((s, _) => saldoCriado = s)
                .Returns(Task.CompletedTask);
            serviceMock.Setup(s => s.AtualizarAsync(It.IsAny<Saldo>(), "senha"))
                .Returns(Task.CompletedTask);

            var handler = new DepositarCommandHandler(serviceMock.Object);

            var command = new DepositarCommand
            {
                ContaId = contaId,
                UsuarioId = usuarioId,
                Valor = 150,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(150, result.Credito);
            Assert.Equal(contaId, result.ContaCorrenteId);
            Assert.Equal(usuarioId, result.UsuarioId);
            serviceMock.Verify(s => s.AdicionarAsync(It.IsAny<Saldo>(), "senha"), Times.Once);
            serviceMock.Verify(s => s.AtualizarAsync(It.IsAny<Saldo>(), "senha"), Times.Once);
        }

        [Fact]
        public async Task Handle_EmCasoDeErroNoUpdate_DeveEstornar()
        {
            var saldo = new Saldo
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Credito = 0
            };

            var serviceMock = new Mock<ISaldoService>();
            serviceMock.Setup(s => s.ObterPorContaCorrenteIdAsync(saldo.ContaCorrenteId, "senha"))
                .ReturnsAsync(saldo);
            serviceMock.Setup(s => s.AtualizarAsync(saldo, "senha"))
                .ThrowsAsync(new Exception("Falha"));
            serviceMock.Setup(s => s.EstornarAsync(
                    It.IsAny<Guid>(),
                    saldo.ContaCorrenteId,
                    100,
                    TipoMovimento.Credito))
                .Returns(Task.CompletedTask);

            var handler = new DepositarCommandHandler(serviceMock.Object);

            var command = new DepositarCommand
            {
                ContaId = saldo.ContaCorrenteId,
                UsuarioId = saldo.UsuarioId,
                Valor = 100,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(100, result.Credito);
            serviceMock.Verify(s => s.EstornarAsync(
                It.IsAny<Guid>(),
                saldo.ContaCorrenteId,
                100,
                TipoMovimento.Credito), Times.Once);
        }
    }
}