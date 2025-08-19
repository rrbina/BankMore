using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class DepositarCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var valor = 300.50m;
            var senha = "senha456";

            var command = new DepositarCommand
            {
                ContaId = contaId,
                UsuarioId = usuarioId,
                Valor = valor,
                Senha = senha
            };

            Assert.Equal(contaId, command.ContaId);
            Assert.Equal(usuarioId, command.UsuarioId);
            Assert.Equal(valor, command.Valor);
            Assert.Equal(senha, command.Senha);
        }
    }
}