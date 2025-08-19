using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using CoreDomain.Entities;
using CoreDomain.Enums;
using DomainServices.Commands;
using DomainServices.Handlers;
using DomainServices.Services.Interfaces;

namespace DomainServices.Tests.Handlers
{
    public class SacarCommandHandlerTests
    {
        [Fact]
        public async Task Handle_SaldoSuficiente_DeveAtualizarEDebitar()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var valor = 100m;

            var saldo = new Saldo
            {
                ContaCorrenteId = contaId,
                UsuarioId = usuarioId,
                Credito = 200,
                Debito = 50
            };

            var saldoService = new Mock<ISaldoService>();
            saldoService.Setup(s => s.ObterPorContaCorrenteIdAsync(contaId, "senha")).ReturnsAsync(saldo);
            saldoService.Setup(s => s.AtualizarAsync(It.IsAny<Saldo>(), "senha")).Returns(Task.CompletedTask);

            var handler = new SacarCommandHandler(saldoService.Object);

            var command = new SacarCommand
            {
                ContaId = contaId,
                UsuarioId = usuarioId,
                Valor = valor,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(150, result.Debito);
            saldoService.Verify(s => s.AtualizarAsync(saldo, "senha"), Times.Once);
        }       


        [Fact]
        public async Task Handle_SaldoInsuficiente_DeveLancarExcecao()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();

            var saldo = new Saldo
            {
                ContaCorrenteId = contaId,
                UsuarioId = usuarioId,
                Credito = 100,
                Debito = 100
            };

            var saldoService = new Mock<ISaldoService>();
            saldoService.Setup(s => s.ObterPorContaCorrenteIdAsync(contaId, "senha")).ReturnsAsync(saldo);

            var handler = new SacarCommandHandler(saldoService.Object);

            var command = new SacarCommand
            {
                ContaId = contaId,
                UsuarioId = usuarioId,
                Valor = 50,
                Senha = "senha"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_AtualizacaoFalha_DeveEstornar()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var valor = 50m;
            var requisicaoId = Guid.NewGuid();

            var saldo = new Saldo
            {
                ContaCorrenteId = contaId,
                UsuarioId = usuarioId,
                Credito = 200,
                Debito = 0
            };

            var saldoService = new Mock<ISaldoService>();
            saldoService.Setup(s => s.ObterPorContaCorrenteIdAsync(contaId, "senha")).ReturnsAsync(saldo);
            saldoService.Setup(s => s.AtualizarAsync(It.IsAny<Saldo>(), "senha")).ThrowsAsync(new Exception());
            saldoService.Setup(s => s.ObterPorUsuarioIdAsync(usuarioId, "senha")).ReturnsAsync(saldo);
            saldoService.Setup(s => s.EstornarAsync(It.IsAny<Guid>(), contaId, valor, TipoMovimento.Debito)).Returns(Task.CompletedTask);

            var handler = new SacarCommandHandler(saldoService.Object);

            var command = new SacarCommand
            {
                ContaId = contaId,
                UsuarioId = usuarioId,
                Valor = valor,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            saldoService.Verify(s => s.EstornarAsync(It.IsAny<Guid>(), contaId, valor, TipoMovimento.Debito), Times.Once);
            Assert.Equal(valor, result.Debito);
        }
    }
}