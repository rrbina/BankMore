using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using MediatR;
using DomainServices.Commands;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;
using CoreDomain.Entities;
using CoreDomain.Enums;

namespace DomainServices.Tests.Handlers
{
    public class AtualizarSaldoCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ComSaldoValidoEValorPositivo_DeveAtualizarCredito()
        {
            var saldo = new Saldo
            {
                ContaCorrenteId = Guid.NewGuid(),
                Credito = 0,
                Debito = 0
            };

            var serviceMock = new Mock<ISaldoService>();
            serviceMock
                .Setup(s => s.ObterPorUsuarioIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ReturnsAsync(saldo);
            serviceMock
                .Setup(s => s.AtualizarAsync(saldo, It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = saldo.ContaCorrenteId,
                Valor = 100,
                Senha = "senha"
            };

            var handler = new AtualizarSaldoCommandHandler(serviceMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(100, saldo.Credito);
            Assert.Equal(Unit.Value, result);
            serviceMock.Verify(s => s.AtualizarAsync(saldo, "senha"), Times.Once);
        }

        [Fact]
        public async Task Handle_ComSaldoValidoEValorNegativo_DeveAtualizarDebito()
        {
            var saldo = new Saldo
            {
                ContaCorrenteId = Guid.NewGuid(),
                Credito = 0,
                Debito = 0
            };

            var serviceMock = new Mock<ISaldoService>();
            serviceMock
                .Setup(s => s.ObterPorUsuarioIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ReturnsAsync(saldo);
            serviceMock
                .Setup(s => s.AtualizarAsync(saldo, It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = saldo.ContaCorrenteId,
                Valor = -150,
                Senha = "senha"
            };

            var handler = new AtualizarSaldoCommandHandler(serviceMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(150, saldo.Debito); // foi subtraído de -150
            Assert.Equal(Unit.Value, result);
            serviceMock.Verify(s => s.AtualizarAsync(saldo, "senha"), Times.Once);
        }

        [Fact]
        public async Task Handle_SaldoNull_NaoDeveAtualizar()
        {
            var serviceMock = new Mock<ISaldoService>();
            serviceMock
                .Setup(s => s.ObterPorUsuarioIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ReturnsAsync((Saldo)null);

            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 200,
                Senha = "senha"
            };

            var handler = new AtualizarSaldoCommandHandler(serviceMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
            serviceMock.Verify(s => s.AtualizarAsync(It.IsAny<Saldo>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ContaIdNaoBate_NaoDeveAtualizar()
        {
            var saldo = new Saldo
            {
                ContaCorrenteId = Guid.NewGuid(),
                Credito = 0
            };

            var serviceMock = new Mock<ISaldoService>();
            serviceMock
                .Setup(s => s.ObterPorUsuarioIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ReturnsAsync(saldo);

            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(), // diferente
                Valor = 200,
                Senha = "senha"
            };

            var handler = new AtualizarSaldoCommandHandler(serviceMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
            serviceMock.Verify(s => s.AtualizarAsync(It.IsAny<Saldo>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_EmCasoDeErro_DeveChamarEstornar()
        {
            var saldo = new Saldo
            {
                ContaCorrenteId = Guid.NewGuid(),
                Credito = 0
            };

            var serviceMock = new Mock<ISaldoService>();
            serviceMock
                .Setup(s => s.ObterPorUsuarioIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
                .ThrowsAsync(new Exception("erro"));

            serviceMock
                .Setup(s => s.EstornarAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<decimal>(),
                    It.IsAny<TipoMovimento>()))
                .Returns(Task.CompletedTask);

            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = saldo.ContaCorrenteId,
                Valor = 150,
                Senha = "senha"
            };

            var handler = new AtualizarSaldoCommandHandler(serviceMock.Object);
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(Unit.Value, result);
            serviceMock.Verify(s => s.EstornarAsync(
                It.IsAny<Guid>(),
                command.ContaCorrenteId,
                command.Valor,
                TipoMovimento.Credito), Times.Once);
        }
    }
}