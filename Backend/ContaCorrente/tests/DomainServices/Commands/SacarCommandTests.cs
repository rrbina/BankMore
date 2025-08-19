using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class SacarCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var valor = 200.75m;
            var senha = "senha123";

            var command = new SacarCommand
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