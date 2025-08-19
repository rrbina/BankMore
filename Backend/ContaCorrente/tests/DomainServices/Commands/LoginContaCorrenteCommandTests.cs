using Xunit;
using DomainServices.Commands;

namespace DomainServices.Tests.Commands
{
    public class LoginContaCorrenteCommandTests
    {
        [Fact]
        public void Propriedades_PodemSerAtribuidasECapturadas()
        {
            var cpf = "11144477735";
            var numeroConta = "1234567890";
            var senha = "senha123";

            var command = new LoginContaCorrenteCommand
            {
                Cpf = cpf,
                NumeroConta = numeroConta,
                Senha = senha
            };

            Assert.Equal(cpf, command.Cpf);
            Assert.Equal(numeroConta, command.NumeroConta);
            Assert.Equal(senha, command.Senha);
        }
    }
}