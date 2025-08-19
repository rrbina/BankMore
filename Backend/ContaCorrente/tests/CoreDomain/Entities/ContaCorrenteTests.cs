using System;
using Xunit;
using CoreDomain.Entities;

namespace CoreDomain.Tests.Entities
{
    public class ContaCorrenteTests
    {
        [Fact]
        public void Construtor_DeveInicializarComValoresCorretos()
        {
            var usuarioId = Guid.NewGuid();
            var senhaHash = "hash123";
            var salt = "salt456";

            var conta = new ContaCorrente(usuarioId, senhaHash, salt);

            Assert.NotEqual(Guid.Empty, conta.Id);
            Assert.True(conta.Ativo);
            Assert.Equal(senhaHash, conta.SenhaHash);
            Assert.Equal(salt, conta.Salt);
            Assert.Equal(Guid.Empty, conta.UsuarioId);
        }

        [Fact]
        public void Inativar_DeveDefinirContaComoInativa()
        {
            
            var conta = new ContaCorrente(Guid.NewGuid(), "hash", "salt");

            
            conta.Inativar();

            
            Assert.False(conta.Ativo);
        }

        [Fact]
        public void AtualizarSenha_DeveAlterarHashESalt()
        {
            
            var conta = new ContaCorrente(Guid.NewGuid(), "oldHash", "oldSalt");
            var novaHash = "newHash";
            var novoSalt = "newSalt";

            
            conta.AtualizarSenha(novaHash, novoSalt);

            
            Assert.Equal(novaHash, conta.SenhaHash);
            Assert.Equal(novoSalt, conta.Salt);
        }

        [Fact]
        public void GerarNumeroConta_DeveRetornar10Digitos()
        {
            
            var numero = ContaCorrente.GerarNumeroConta();

            
            Assert.Equal(10, numero.Length);
            Assert.True(long.TryParse(numero, out _));
        }
    }
}