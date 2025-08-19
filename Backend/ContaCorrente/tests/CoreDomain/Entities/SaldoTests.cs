using System;
using Xunit;
using CoreDomain.Entities;

namespace CoreDomain.Tests.Entities
{
    public class SaldoTests
    {
        [Fact]
        public void ConstrutorPadrao_DevePermitirInstanciacao()
        {
            var saldo = new Saldo();

            Assert.NotNull(saldo);
        }

        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var id = Guid.NewGuid();
            var contaId = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();
            var credito = 1000m;
            var debito = 250m;

            var saldo = new Saldo
            {
                Id = id,
                ContaCorrenteId = contaId,
                UsuarioId = usuarioId,
                Credito = credito,
                Debito = debito
            };

            Assert.Equal(id, saldo.Id);
            Assert.Equal(contaId, saldo.ContaCorrenteId);
            Assert.Equal(usuarioId, saldo.UsuarioId);
            Assert.Equal(credito, saldo.Credito);
            Assert.Equal(debito, saldo.Debito);
        }
    }
}