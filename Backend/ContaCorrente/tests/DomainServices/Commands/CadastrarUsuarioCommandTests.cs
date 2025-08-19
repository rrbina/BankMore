using Xunit;
using DomainServices.Commands.Usuario;

namespace DomainServices.Tests.Commands.Usuario
{
    public class CadastrarUsuarioCommandTests
    {
        [Fact]
        public void ConstrutorComParametros_DeveAtribuirPropriedadesCorretamente()
        {
            var cpf = "11144477735";
            var nome = "João";
            var endereco = "Rua X, 123";

            var command = new CadastrarUsuarioCommand(cpf, nome, endereco);

            Assert.Equal(cpf, command.Cpf);
            Assert.Equal(nome, command.Nome);
            Assert.Equal(endereco, command.Endereco);
        }

        [Fact]
        public void ConstrutorPadrao_PermiteAtribuicaoPosterior()
        {
            var command = new CadastrarUsuarioCommand
            {
                Cpf = "11144477735",
                Nome = "João",
                Endereco = "Rua X, 123",
                Senha = "senha123"
            };

            Assert.Equal("11144477735", command.Cpf);
            Assert.Equal("João", command.Nome);
            Assert.Equal("Rua X, 123", command.Endereco);
            Assert.Equal("senha123", command.Senha);
        }
    }
}