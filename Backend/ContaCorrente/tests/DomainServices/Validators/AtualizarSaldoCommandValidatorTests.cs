using System;
using Xunit;
using DomainServices.Validators;
using DomainServices.Commands;
using FluentValidation.TestHelper;

namespace UnitTests.DomainServices.Validators
{
    public class AtualizarSaldoCommandValidatorTests
    {
        private readonly AtualizarSaldoCommandValidator _validator;

        public AtualizarSaldoCommandValidatorTests()
        {
            _validator = new AtualizarSaldoCommandValidator();
        }

        [Fact]
        public void UsuarioId_Vazio_DeveRetornarErro()
        {
            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.Empty,
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 100
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.UsuarioId)
                  .WithErrorMessage("UsuarioId é obrigatório.");
        }

        [Fact]
        public void ContaCorrenteId_Vazio_DeveRetornarErro()
        {
            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = Guid.Empty,
                Valor = 100
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.ContaCorrenteId)
                  .WithErrorMessage("ContaCorrenteId é obrigatório.");
        }

        [Fact]
        public void Valor_IgualAZero_DeveRetornarErro()
        {
            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 0
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Valor)
                  .WithErrorMessage("Valor não pode ser zero.");
        }

        [Fact]
        public void TodosOsCamposValidos_NaoDeveRetornarErro()
        {
            var command = new AtualizarSaldoCommand
            {
                UsuarioId = Guid.NewGuid(),
                ContaCorrenteId = Guid.NewGuid(),
                Valor = 100
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}