using System;
using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Commands;
using DomainServices.Commands.Validators;

namespace UnitTests.DomainServices.Validators
{
    public class InativarContaCorrenteCommandValidatorTests
    {
        private readonly InativarContaCorrenteCommandValidator _validator;

        public InativarContaCorrenteCommandValidatorTests()
        {
            _validator = new InativarContaCorrenteCommandValidator();
        }

        [Fact]
        public void UsuarioId_Vazio_DeveRetornarErro()
        {
            var command = new InativarContaCorrenteCommand
            {
                UsuarioId = Guid.Empty,
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.UsuarioId)
                  .WithErrorMessage("Identificação do usuário é obrigatória.");
        }

        [Fact]
        public void Senha_Vazia_DeveRetornarErro()
        {
            var command = new InativarContaCorrenteCommand
            {
                UsuarioId = Guid.NewGuid(),
                Senha = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Senha)
                  .WithErrorMessage("Senha é obrigatória.");
        }

        [Fact]
        public void CamposValidos_NaoDeveRetornarErro()
        {
            var command = new InativarContaCorrenteCommand
            {
                UsuarioId = Guid.NewGuid(),
                Senha = "senha123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}