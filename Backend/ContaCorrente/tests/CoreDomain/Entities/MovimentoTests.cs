using System;
using Xunit;
using CoreDomain.Entities;
using CoreDomain.Enums;

namespace CoreDomain.Tests.Entities
{
    public class MovimentoTests
    {
        [Fact]
        public void Construtor_DeveInicializarComValoresCorretos()
        {
            var contaCorrenteId = Guid.NewGuid();
            var valor = 100.50m;
            var tipo = TipoMovimento.Debito;
            var idRequisicao = Guid.NewGuid();

            var movimento = new Movimento(contaCorrenteId, valor, tipo, idRequisicao);

            Assert.NotEqual(Guid.Empty, movimento.Id);
            Assert.Equal(contaCorrenteId, movimento.ContaCorrenteId);
            Assert.Equal(valor, movimento.Valor);
            Assert.Equal(tipo, movimento.Tipo);
            Assert.Equal(idRequisicao, movimento.IdRequisicao);
            Assert.False(string.IsNullOrWhiteSpace(movimento.DataMovimento));
            Assert.True(DateTime.TryParseExact(movimento.DataMovimento, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out _));
        }

        [Fact]
        public void ConstrutorPadrao_DevePermitirInstanciacaoViaHeranca()
        {
            var movimento = new MovimentoFake();

            Assert.NotNull(movimento);
        }

        private class MovimentoFake : Movimento
        {
        }
    }
}