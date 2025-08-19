using System;
using Xunit;
using DomainServices.Validators.Usuario;
using DomainServices.Commands.Usuario;
using FluentValidation.TestHelper;

namespace UnitTests.DomainServices.Validators.Usuario
{
    public class AlterarSenhaCommandValidatorTests
    {
        private readonly AlterarSenhaCommandValidator _validator;

        public AlterarSenhaCommandValidatorTests()
        {
            _validator = new AlterarSenhaCommandValidator();
        }

        [Fact]
        public void SenhaAtual_Vazia_DeveRetornarErro()
        {
            var command = new AlterarSenhaCommand
            {
                SenhaAtual = "",
                NovaSenha = "novaSenha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.SenhaAtual)
                  .WithErrorMessage("A senha atual é obrigatória.");
        }

        [Fact]
        public void NovaSenha_Vazia_DeveRetornarErro()
        {
            var command = new AlterarSenhaCommand
            {
                SenhaAtual = "senhaAtual123",
                NovaSenha = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.NovaSenha)
                  .WithErrorMessage("A nova senha é obrigatória.");
        }

        [Fact]
        public void NovaSenha_MenorQueSeisCaracteres_DeveRetornarErro()
        {
            var command = new AlterarSenhaCommand
            {
                SenhaAtual = "senhaAtual123",
                NovaSenha = "123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.NovaSenha)
                  .WithErrorMessage("A nova senha deve conter no mínimo 6 caracteres.");
        }

        [Fact]
        public void CamposValidos_NaoDeveRetornarErro()
        {
            var command = new AlterarSenhaCommand
            {
                SenhaAtual = "senhaAtual123",
                NovaSenha = "novaSenha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}