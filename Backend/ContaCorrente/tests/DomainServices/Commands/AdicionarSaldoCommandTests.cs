using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class AdicionarSaldoCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var credito = 100.25m;
            var debito = 50.75m;
            var senha = "senha123";

            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = contaId,
                UsuarioId = usuarioId,
                Credito = credito,
                Debito = debito,
                Senha = senha
            };

            Assert.Equal(contaId, command.ContaCorrenteId);
            Assert.Equal(usuarioId, command.UsuarioId);
            Assert.Equal(credito, command.Credito);
            Assert.Equal(debito, command.Debito);
            Assert.Equal(senha, command.Senha);
        }
    }
}