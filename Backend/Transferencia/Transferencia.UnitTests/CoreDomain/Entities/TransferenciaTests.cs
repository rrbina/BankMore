using System;
using Transferencia.CoreDomain.Entities;
using Xunit;

namespace Transferencia.UnitTests.CoreDomain.Entities
{
    public class TransferenciaTests
    {
        [Fact]
        public void Construtor_ComParametros_DeveAtribuirCorretamente()
        {
            var origemId = Guid.NewGuid();
            var destinoId = Guid.NewGuid();
            var valor = 500.75m;
            var id = Guid.NewGuid();

            var transferencia = new Transferencia.CoreDomain.Entities.Transferencia(origemId, destinoId, valor, id);

            Assert.Equal(origemId, transferencia.ContaCorrenteOrigemId);
            Assert.Equal(destinoId, transferencia.ContaCorrenteDestinoId);
            Assert.Equal(valor, transferencia.Valor);
            Assert.Equal(id, transferencia.Id);

            DateTime parsedDate;
            var dataValida = DateTime.TryParseExact(
                transferencia.DataMovimento,
                "dd/MM/yyyy",
                null,
                System.Globalization.DateTimeStyles.None,
                out parsedDate
            );

            Assert.True(dataValida);
        }

        [Fact]
        public void Construtor_SemParametros_DevePermitirSetManual()
        {
            var transferencia = new Transferencia.CoreDomain.Entities.Transferencia
            {
                Id = Guid.NewGuid(),
                ContaCorrenteOrigemId = Guid.NewGuid(),
                ContaCorrenteDestinoId = Guid.NewGuid(),
                Valor = 123.45m,
                DataMovimento = "01/01/2025"
            };

            Assert.NotEqual(Guid.Empty, transferencia.Id);
            Assert.NotEqual(Guid.Empty, transferencia.ContaCorrenteOrigemId);
            Assert.NotEqual(Guid.Empty, transferencia.ContaCorrenteDestinoId);
            Assert.Equal(123.45m, transferencia.Valor);
            Assert.Equal("01/01/2025", transferencia.DataMovimento);
        }
    }
}
