using System;
using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Commands;
using DomainServices.Commands.Validators;

namespace UnitTests.DomainServices.Validators
{
    public class MovimentarContaCorrenteCommandValidatorTests
    {
        private readonly MovimentarContaCorrenteCommandValidator _validator;

        public MovimentarContaCorrenteCommandValidatorTests()
        {
            _validator = new MovimentarContaCorrenteCommandValidator();
        }

        [Fact]
        public void IdRequisicao_Vazio_DeveRetornarErro()
        {
            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.Empty,
                UsuarioId = Guid.NewGuid(),
                Valor = 100,
                Tipo = "C"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.IdRequisicao)
                  .WithErrorMessage("Id da requisição é obrigatório");
        }

        [Fact]
        public void UsuarioId_Vazio_DeveRetornarErro()
        {
            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = Guid.Empty,
                Valor = 100,
                Tipo = "C"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.UsuarioId)
                  .WithErrorMessage("Id do usuário é obrigatório");
        }

        [Fact]
        public void Valor_MenorOuIgualAZero_DeveRetornarErro()
        {
            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Valor = 0,
                Tipo = "C"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Valor)
                  .WithErrorMessage("Valor deve ser maior que zero");
        }

        [Fact]
        public void Tipo_Vazio_DeveRetornarErro()
        {
            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Valor = 100,
                Tipo = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Tipo)
                  .WithErrorMessage("Tipo é obrigatório");
        }

        [Fact]
        public void Tipo_Invalido_DeveRetornarErro()
        {
            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Valor = 100,
                Tipo = "X"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Tipo)
                  .WithErrorMessage("Tipo deve ser 'C' para crédito ou 'D' para débito");
        }

        [Fact]
        public void CamposValidos_NaoDeveRetornarErro()
        {
            var command = new MovimentarContaCorrenteCommand
            {
                IdRequisicao = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Valor = 100,
                Tipo = "D"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}