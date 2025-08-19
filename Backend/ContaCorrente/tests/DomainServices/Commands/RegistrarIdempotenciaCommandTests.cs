using System;
using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class RegistrarIdempotenciaCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var chave = Guid.NewGuid();
            var requisicao = "requisicao-json";
            var resultado = "resultado-json";

            var command = new RegistrarIdempotenciaCommand
            {
                Chave = chave,
                Requisicao = requisicao,
                Resultado = resultado
            };

            Assert.Equal(chave, command.Chave);
            Assert.Equal(requisicao, command.Requisicao);
            Assert.Equal(resultado, command.Resultado);
        }
    }
}