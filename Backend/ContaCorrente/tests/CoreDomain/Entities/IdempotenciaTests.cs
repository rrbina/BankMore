using System;
using Xunit;
using CoreDomain.Entities;

namespace CoreDomain.Tests.Entities
{
    public class IdempotenciaTests
    {
        [Fact]
        public void Construtor_DeveInicializarComValoresCorretos()
        {
            var chave = Guid.NewGuid();
            var requisicao = "request";
            var resultado = "response";

            var idempotencia = new Idempotencia(chave, requisicao, resultado);

            Assert.Equal(chave, idempotencia.Chave);
            Assert.Equal(requisicao, idempotencia.Requisicao);
            Assert.Equal(resultado, idempotencia.Resultado);
        }

        [Fact]
        public void ConstrutorPadrao_DevePermitirInstanciacaoViaHeranca()
        {
            var idempotencia = new IdempotenciaFake();

            Assert.NotNull(idempotencia);
        }

        private class IdempotenciaFake : Idempotencia
        {
        }
    }
}