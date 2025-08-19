using System;
using Xunit;
using CoreDomain.Entities;
using CoreDomain.ValueObjects;

namespace CoreDomain.Tests.Entities
{
    public class UsuarioTests
    {
        [Fact]
        public void Construtor_DeveInicializarComValoresCorretos()
        {
            var cpf = new CPF("11144477735");
            var nome = "João Silva";
            var endereco = "Rua Teste, 123";

            var usuario = new Usuario(cpf, endereco, nome);

            Assert.NotEqual(Guid.Empty, usuario.Id);
            Assert.Equal(cpf, usuario.Cpf);
            Assert.Equal(nome, usuario.Nome);
            Assert.Equal(endereco, usuario.Endereco);
        }

        [Fact]
        public void ConstrutorPadrao_DevePermitirInstanciacaoVazia()
        {
            var usuario = new Usuario();

            Assert.NotNull(usuario);
        }
    }
}