using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Commands.Usuario;
using DomainServices.Validators.Usuario;

namespace UnitTests.DomainServices.Validators.Usuario
{
    public class CadastrarUsuarioCommandValidatorTests
    {
        private readonly CadastrarUsuarioCommandValidator _validator;

        public CadastrarUsuarioCommandValidatorTests()
        {
            _validator = new CadastrarUsuarioCommandValidator();
        }

        [Fact]
        public void Cpf_Vazio_DeveRetornarErro()
        {
            var command = new CadastrarUsuarioCommand
            {
                Cpf = "",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF é obrigatório.");
        }

        [Fact]
        public void Cpf_TamanhoInvalido_DeveRetornarErro()
        {
            var command = new CadastrarUsuarioCommand
            {
                Cpf = "12345",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF deve conter 11 dígitos numéricos.");
        }

        [Fact]
        public void Senha_Vazia_DeveRetornarErro()
        {
            var command = new CadastrarUsuarioCommand
            {
                Cpf = "12345678901",
                Senha = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Senha)
                  .WithErrorMessage("Senha é obrigatória.");
        }

        [Fact]
        public void Senha_MenorQueSeisCaracteres_DeveRetornarErro()
        {
            var command = new CadastrarUsuarioCommand
            {
                Cpf = "12345678901",
                Senha = "123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Senha)
                  .WithErrorMessage("Senha deve conter no mínimo 6 caracteres.");
        }

        [Fact]
        public void CamposValidos_NaoDeveRetornarErro()
        {
            var command = new CadastrarUsuarioCommand
            {
                Cpf = "12345678901",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}