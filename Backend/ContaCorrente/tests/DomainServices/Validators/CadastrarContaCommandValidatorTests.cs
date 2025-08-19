using System;
using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Validators;
using DomainServices.Commands;

namespace UnitTests.DomainServices.Validators
{
    public class CadastrarContaCorrenteCommandValidatorTests
    {
        private readonly CadastrarContaCorrenteCommandValidator _validator;

        public CadastrarContaCorrenteCommandValidatorTests()
        {
            _validator = new CadastrarContaCorrenteCommandValidator();
        }

        [Fact]
        public void Nome_Vazio_DeveRetornarErro()
        {
            var command = new CadastrarContaCommand
            {
                Nome = "",
                Cpf = "52998224725",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Nome)
                  .WithErrorMessage("Nome é obrigatório");
        }

        [Fact]
        public void Cpf_Vazio_DeveRetornarErro()
        {
            var command = new CadastrarContaCommand
            {
                Nome = "João",
                Cpf = "",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF é obrigatório");
        }

        [Fact]
        public void Cpf_Invalido_DeveRetornarErro()
        {
            var command = new CadastrarContaCommand
            {
                Nome = "João",
                Cpf = "12345678900",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF inválido");
        }

        [Fact]
        public void Senha_Vazia_DeveRetornarErro()
        {
            var command = new CadastrarContaCommand
            {
                Nome = "João",
                Cpf = "52998224725",
                Senha = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Senha)
                  .WithErrorMessage("Senha é obrigatória");
        }

        [Fact]
        public void TodosOsCamposValidos_NaoDeveRetornarErro()
        {
            var command = new CadastrarContaCommand
            {
                Nome = "João",
                Cpf = "52998224725",
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}