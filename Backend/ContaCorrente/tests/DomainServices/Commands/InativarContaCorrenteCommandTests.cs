using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class InativarContaCorrenteCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var usuarioId = Guid.NewGuid();
            var senha = "minhaSenha";

            var command = new InativarContaCorrenteCommand
            {
                UsuarioId = usuarioId,
                Senha = senha
            };

            Assert.Equal(usuarioId, command.UsuarioId);
            Assert.Equal(senha, command.Senha);
        }
    }
}