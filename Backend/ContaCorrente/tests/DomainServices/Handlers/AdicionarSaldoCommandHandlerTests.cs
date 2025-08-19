using Xunit;
using System;
using System.Threading.Tasks;
using Xunit;
using DomainServices.Handlers;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;
using CoreDomain.Entities;
using Moq;

namespace DomainServices.Tests.Handlers
{
    public class AdicionarSaldoCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_DeveAdicionarSaldoERetornarId()
        {
            var saldoServiceMock = new Mock<ISaldoService>();

            var handler = new AdicionarSaldoCommandHandler(saldoServiceMock.Object);

            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Credito = 100,
                Debito = 0,
                Senha = "senha123"
            };

            Guid? saldoIdCapturado = null;
            saldoServiceMock
                .Setup(s => s.AdicionarAsync(It.IsAny<Saldo>(), command.Senha))
                .Callback<Saldo, string>((s, _) => saldoIdCapturado = s.Id)
                .Returns(Task.CompletedTask);

            var resultado = await handler.HandleAsync(command);

            Assert.NotEqual(Guid.Empty, resultado);
            Assert.Equal(saldoIdCapturado, resultado);
        }
    }
}