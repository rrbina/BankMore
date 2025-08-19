using System;
using Xunit;
using DomainServices.Commands.Usuario;

namespace DomainServices.Tests.Commands.Usuario
{
    public class AtualizarUsuarioCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var usuarioId = Guid.NewGuid();
            var nome = "Maria";
            var endereco = "Rua das Flores, 123";
            var cpf = "11144477735";

            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = usuarioId,
                Nome = nome,
                Endereco = endereco,
                Cpf = cpf
            };

            Assert.Equal(usuarioId, command.UsuarioId);
            Assert.Equal(nome, command.Nome);
            Assert.Equal(endereco, command.Endereco);
            Assert.Equal(cpf, command.Cpf);
        }
    }
}
