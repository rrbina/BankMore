using System;
using Transferencia.DomainServices.Commands;
using Xunit;

namespace Transferencia.UnitTests.DomainServices.Commands
{
    public class EfetuarTransferenciaCommandTests
    {
        [Fact]
        public void Propriedades_DevemSerAtribuidasCorretamente()
        {
            var idRequisicao = Guid.NewGuid();
            var origemId = Guid.NewGuid();
            var destinoId = Guid.NewGuid();
            var valor = 150.99m;
            var senha = "minhaSenha123";

            var command = new EfetuarTransferenciaCommand
            {
                IdRequisicao = idRequisicao,
                ContaCorrenteIdOrigem = origemId,
                ContaCorrenteIdDestino = destinoId,
                Valor = valor,
                Senha = senha
            };

            Assert.Equal(idRequisicao, command.IdRequisicao);
            Assert.Equal(origemId, command.ContaCorrenteIdOrigem);
            Assert.Equal(destinoId, command.ContaCorrenteIdDestino);
            Assert.Equal(valor, command.Valor);
            Assert.Equal(senha, command.Senha);
        }
    }
}