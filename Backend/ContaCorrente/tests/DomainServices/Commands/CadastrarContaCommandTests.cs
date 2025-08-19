using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class CadastrarContaCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var nome = "Carlos";
            var endereco = "Av. Central, 456";
            var cpf = "11144477735";
            var senha = "minhaSenha123";

            var command = new CadastrarContaCommand
            {
                Nome = nome,
                Endereco = endereco,
                Cpf = cpf,
                Senha = senha
            };

            Assert.Equal(nome, command.Nome);
            Assert.Equal(endereco, command.Endereco);
            Assert.Equal(cpf, command.Cpf);
            Assert.Equal(senha, command.Senha);
        }
    }
}