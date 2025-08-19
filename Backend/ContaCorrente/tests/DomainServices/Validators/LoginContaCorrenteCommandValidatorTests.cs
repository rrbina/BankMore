using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Commands;
using DomainServices.Commands.Validators;

namespace UnitTests.DomainServices.Validators
{
    public class LoginContaCorrenteCommandValidatorTests
    {
        private readonly LoginContaCorrenteCommandValidator _validator;

        public LoginContaCorrenteCommandValidatorTests()
        {
            _validator = new LoginContaCorrenteCommandValidator();
        }

        [Fact]
        public void Senha_Vazia_DeveRetornarErro()
        {
            var command = new LoginContaCorrenteCommand
            {
                Cpf = "12345678901",
                NumeroConta = "0001234567",
                Senha = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Senha)
                  .WithErrorMessage("Senha é obrigatória.");
        }

        [Fact]
        public void CpfENumeroConta_Vazios_DeveRetornarErro()
        {
            var command = new LoginContaCorrenteCommand
            {
                Cpf = "",
                NumeroConta = "",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c)
                  .WithErrorMessage("Informe o CPF ou o número da conta.");
        }

        [Fact]
        public void ApenasCpfPreenchido_DeveSerValido()
        {
            var command = new LoginContaCorrenteCommand
            {
                Cpf = "12345678901",
                NumeroConta = "",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void ApenasNumeroContaPreenchido_DeveSerValido()
        {
            var command = new LoginContaCorrenteCommand
            {
                Cpf = "",
                NumeroConta = "0001234567",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void CpfENumeroContaPreenchidos_DeveSerValido()
        {
            var command = new LoginContaCorrenteCommand
            {
                Cpf = "12345678901",
                NumeroConta = "0001234567",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}