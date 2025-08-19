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
    public class MovimentarContaCorrenteCommandHandlerTests
    {
        [Fact]
        public async Task Handle_TipoInvalido_DeveLancarInvalidOperationException()
        {
            var movAppService = new Mock<IMovimentacaoAppService>();
            var saldoService = new Mock<ISaldoService>();

            var handler = new MovimentarContaCorrenteCommandHandler(movAppService.Object, saldoService.Object);

            var command = new MovimentarContaCorrenteCommand
            {
                Tipo = "TIPO_INVALIDO"
            };

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_MovimentacaoBemSucedida_DeveRetornarSaldo()
        {
            var usuarioId = Guid.NewGuid();
            var saldo = new Saldo
            {
                UsuarioId = usuarioId,
                ContaCorrenteId = Guid.NewGuid(),
                Credito = 0,
                Debito = 0
            };

            var movAppService = new Mock<IMovimentacaoAppService>();
            movAppService
                .Setup(m => m.MovimentarAsync(It.IsAny<Guid>(), usuarioId, It.IsAny<Guid?>(), TipoMovimento.Credito, 100, "senha"))
                .Returns(Task.CompletedTask);

            var saldoService = new Mock<ISaldoService>();
            saldoService
                .Setup(s => s.ObterPorUsuarioIdAsync(usuarioId, "senha"))
                .ReturnsAsync(saldo);

            var handler = new MovimentarContaCorrenteCommandHandler(movAppService.Object, saldoService.Object);

            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = usuarioId,
                ContaCorrenteId = saldo.ContaCorrenteId,
                Tipo = "Credito",
                Valor = 100,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(saldo, result);
        }

        [Fact]
        public async Task Handle_MovimentacaoLancaInvalidOperationException_DeveIgnorarEContinuar()
        {
            var usuarioId = Guid.NewGuid();
            var saldo = new Saldo
            {
                UsuarioId = usuarioId,
                ContaCorrenteId = Guid.NewGuid()
            };

            var movAppService = new Mock<IMovimentacaoAppService>();
            movAppService
                .Setup(m => m.MovimentarAsync(It.IsAny<Guid>(), usuarioId, It.IsAny<Guid?>(), TipoMovimento.Debito, 50, "senha"))
                .ThrowsAsync(new InvalidOperationException("qualquer erro"));

            var saldoService = new Mock<ISaldoService>();
            saldoService
                .Setup(s => s.ObterPorUsuarioIdAsync(usuarioId, "senha"))
                .ReturnsAsync(saldo);

            var handler = new MovimentarContaCorrenteCommandHandler(movAppService.Object, saldoService.Object);

            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = usuarioId,
                ContaCorrenteId = saldo.ContaCorrenteId,
                Tipo = "Debito",
                Valor = 50,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(saldo, result);
        }

        [Fact]
        public async Task Handle_MovimentacaoLancaException_DeveChamarEstornarEContinuar()
        {
            var usuarioId = Guid.NewGuid();
            var contaId = Guid.NewGuid();
            var requisicaoId = Guid.NewGuid();
            var valor = 75m;

            var saldo = new Saldo
            {
                UsuarioId = usuarioId,
                ContaCorrenteId = contaId
            };

            var movAppService = new Mock<IMovimentacaoAppService>();
            movAppService
                .Setup(m => m.MovimentarAsync(requisicaoId, usuarioId, contaId, TipoMovimento.Credito, valor, "senha"))
                .ThrowsAsync(new Exception("Erro inesperado"));

            var saldoService = new Mock<ISaldoService>();
            saldoService
                .Setup(s => s.ObterPorUsuarioIdAsync(usuarioId, "senha"))
                .ReturnsAsync(saldo);

            saldoService
                .Setup(s => s.EstornarAsync(requisicaoId, contaId, valor, TipoMovimento.Credito))
                .Returns(Task.CompletedTask);

            var handler = new MovimentarContaCorrenteCommandHandler(movAppService.Object, saldoService.Object);

            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = requisicaoId,
                UsuarioId = usuarioId,
                ContaCorrenteId = contaId,
                Tipo = "Credito",
                Valor = valor,
                Senha = "senha"
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.Equal(saldo, result);
            saldoService.Verify(s => s.EstornarAsync(requisicaoId, contaId, valor, TipoMovimento.Credito), Times.Once);
        }
    }
}