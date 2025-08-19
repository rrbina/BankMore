using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class AtualizarSaldoCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var usuarioId = Guid.NewGuid();
            var contaCorrenteId = Guid.NewGuid();
            var valor = 500m;
            var senha = "senha456";

            var command = new AtualizarSaldoCommand
            {
                UsuarioId = usuarioId,
                ContaCorrenteId = contaCorrenteId,
                Valor = valor,
                Senha = senha
            };

            Assert.Equal(usuarioId, command.UsuarioId);
            Assert.Equal(contaCorrenteId, command.ContaCorrenteId);
            Assert.Equal(valor, command.Valor);
            Assert.Equal(senha, command.Senha);
        }
    }
}