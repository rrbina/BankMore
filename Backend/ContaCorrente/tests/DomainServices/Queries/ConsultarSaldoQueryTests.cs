using System;
using Xunit;
using DomainServices.Queries;

namespace UnitTests.DomainServices.Queries
{
    public class ConsultarSaldoQueryResultTests
    {
        [Fact]
        public void Properties_ShouldAssignAndReturnCorrectValues()
        {
            var result = new ConsultarSaldoQueryResult
            {
                NumeroConta = "123456",
                NomeTitular = "João da Silva",
                DataConsulta = new DateTime(2025, 8, 18),
                Saldo = 1500.75m
            };

            Assert.Equal("123456", result.NumeroConta);
            Assert.Equal("João da Silva", result.NomeTitular);
            Assert.Equal(new DateTime(2025, 8, 18), result.DataConsulta);
            Assert.Equal(1500.75m, result.Saldo);
        }

        [Fact]
        public void DefaultConstructor_ShouldInitializePropertiesWithDefaults()
        {
            var result = new ConsultarSaldoQueryResult();

            Assert.Null(result.NumeroConta);
            Assert.Null(result.NomeTitular);
            Assert.Equal(default(DateTime), result.DataConsulta);
            Assert.Equal(0m, result.Saldo);
        }
    }
}
