using System;
using Transferencia.CoreDomain.Entities;
using Xunit;

namespace Transferencia.UnitTests.CoreDomain.Entities
{
    public class IdempotenciaTests
    {
        [Fact]
        public void Construtor_ComParametros_DeveAtribuirPropriedades()
        {
            var chave = Guid.NewGuid();
            var requisicao = "{ \"a\": 1 }";
            var resultado = "{ \"b\": 2 }";

            var idempotencia = new Idempotencia(chave, requisicao, resultado);

            Assert.Equal(chave, idempotencia.Chave);
            Assert.Equal(requisicao, idempotencia.Requisicao);
            Assert.Equal(resultado, idempotencia.Resultado);
        }

        [Fact]
        public void Construtor_SemParametros_DevePermitirSetPropriedades()
        {
            var chave = Guid.NewGuid();
            var requisicao = "{ \"x\": true }";
            var resultado = "{ \"y\": false }";

            var idempotencia = new Idempotencia
            {
                Chave = chave,
                Requisicao = requisicao,
                Resultado = resultado
            };

            Assert.Equal(chave, idempotencia.Chave);
            Assert.Equal(requisicao, idempotencia.Requisicao);
            Assert.Equal(resultado, idempotencia.Resultado);
        }
    }
}