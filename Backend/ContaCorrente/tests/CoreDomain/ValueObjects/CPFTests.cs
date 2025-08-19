using System;
using Xunit;
using CoreDomain.ValueObjects;
using BankMore.Events.Exceptions;

namespace CoreDomain.Tests.ValueObjects
{
    public class CPFTests
    {
        [Fact]
        public void Construtor_DeveArmazenarCpfValido()
        {
            var cpf = new CPF("123.456.789-09");

            Assert.Equal("12345678909", cpf.Valor);
        }

        [Theory]
        [InlineData("111.111.111-11")]
        [InlineData("12345678900")]
        [InlineData("")]
        [InlineData(null)]
        public void Construtor_ComCpfInvalido_DeveLancarExcecao(string cpfInvalido)
        {
            Assert.Throws<BankMoreException>(() => new CPF(cpfInvalido));
        }

        [Fact]
        public void ToString_DeveRetornarValor()
        {
            var cpf = new CPF("123.456.789-09");

            Assert.Equal("12345678909", cpf.ToString());
        }

        [Fact]
        public void Equals_DeveRetornarTrueParaCpfsIguais()
        {
            var cpf1 = new CPF("123.456.789-09");
            var cpf2 = new CPF("12345678909");

            Assert.Equal(cpf1, cpf2);
            Assert.True(cpf1.Equals(cpf2));
            Assert.Equal(cpf1.GetHashCode(), cpf2.GetHashCode());
        }

        [Fact]
        public void Equals_DeveRetornarFalseParaCpfsDiferentes()
        {
            var cpf1 = new CPF("123.456.789-09");
            var cpf2 = new CPF("987.654.321-00");

            Assert.NotEqual(cpf1, cpf2);
            Assert.False(cpf1.Equals(cpf2));
        }

        [Fact]
        public void ImplicitOperator_DeveConverterParaString()
        {
            var cpf = new CPF("123.456.789-09");

            string valor = cpf;

            Assert.Equal("12345678909", valor);
        }

        [Fact]
        public void ExplicitOperator_DeveConverterDeStringParaCpf()
        {
            CPF cpf = (CPF)"123.456.789-09";

            Assert.Equal("12345678909", cpf.Valor);
        }
    }
}