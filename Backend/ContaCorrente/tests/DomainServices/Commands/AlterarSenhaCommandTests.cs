using System;
using Xunit;
using DomainServices.Commands.Usuario;

namespace DomainServices.Tests.Commands.Usuario
{
    public class AlterarSenhaCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var contaId = Guid.NewGuid();
            var senhaAtual = "senha-antiga";
            var novaSenha = "senha-nova";

            var command = new AlterarSenhaCommand
            {
                ContaId = contaId,
                SenhaAtual = senhaAtual,
                NovaSenha = novaSenha
            };

            Assert.Equal(contaId, command.ContaId);
            Assert.Equal(senhaAtual, command.SenhaAtual);
            Assert.Equal(novaSenha, command.NovaSenha);
        }
    }
}