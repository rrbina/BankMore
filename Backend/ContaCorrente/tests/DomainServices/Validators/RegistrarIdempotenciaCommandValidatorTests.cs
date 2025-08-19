using System;
using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Commands;
using DomainServices.Commands.Validators;

namespace UnitTests.DomainServices.Validators
{
    public class RegistrarIdempotenciaCommandValidatorTests
    {
        private readonly RegistrarIdempotenciaCommandValidator _validator;

        public RegistrarIdempotenciaCommandValidatorTests()
        {
            _validator = new RegistrarIdempotenciaCommandValidator();
        }        

        [Fact]
        public void Requisicao_Vazia_DeveRetornarErro()
        {
            var command = new RegistrarIdempotenciaCommand
            {
                Chave = Guid.Empty,
                Requisicao = "",
                Resultado = "{}"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Requisicao)
                  .WithErrorMessage("A requisição é obrigatória.");
        }

        [Fact]
        public void Resultado_Vazio_DeveRetornarErro()
        {
            var command = new RegistrarIdempotenciaCommand
            {
                Chave = Guid.Empty,
                Requisicao = "{}",
                Resultado = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Resultado)
                  .WithErrorMessage("O resultado é obrigatório.");
        }
    }
}