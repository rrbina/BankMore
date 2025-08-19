using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class MovimentarContaCorrenteCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var idRequisicao = Guid.NewGuid();
            var tipo = "Debito";
            var valor = 75.5m;
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var senha = "senha!";

            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = idRequisicao,
                Tipo = tipo,
                Valor = valor,
                ContaCorrenteId = contaId,
                UsuarioId = usuarioId,
                Senha = senha
            };

            Assert.Equal(idRequisicao, command.IdRequisicao);
            Assert.Equal(tipo, command.Tipo);
            Assert.Equal(valor, command.Valor);
            Assert.Equal(contaId, command.ContaCorrenteId);
            Assert.Equal(usuarioId, command.UsuarioId);
            Assert.Equal(senha, command.Senha);
        }
    }
}