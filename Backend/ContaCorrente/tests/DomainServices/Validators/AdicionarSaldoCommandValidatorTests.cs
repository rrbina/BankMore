using System;
using Xunit;
using DomainServices.Validators;
using DomainServices.Commands;
using FluentValidation.TestHelper;

namespace UnitTests.DomainServices.Validators
{
    public class AdicionarSaldoCommandValidatorTests
    {
        private readonly AdicionarSaldoCommandValidator _validator;

        public AdicionarSaldoCommandValidatorTests()
        {
            _validator = new AdicionarSaldoCommandValidator();
        }

        [Fact]
        public void ContaCorrenteId_Vazio_DeveRetornarErro()
        {
            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = Guid.Empty,
                UsuarioId = Guid.NewGuid(),
                Credito = 100,
                Debito = 0
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.ContaCorrenteId)
                  .WithErrorMessage("ContaCorrenteId é obrigatório.");
        }

        [Fact]
        public void UsuarioId_Vazio_DeveRetornarErro()
        {
            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.Empty,
                Credito = 100,
                Debito = 0
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.UsuarioId)
                  .WithErrorMessage("UsuarioId é obrigatório.");
        }

        [Fact]
        public void Credito_Negativo_DeveRetornarErro()
        {
            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Credito = -50,
                Debito = 0
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Credito)
                  .WithErrorMessage("Credito não pode ser negativo.");
        }

        [Fact]
        public void Debito_Negativo_DeveRetornarErro()
        {
            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Credito = 0,
                Debito = -25
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Debito)
                  .WithErrorMessage("Debito não pode ser negativo.");
        }

        [Fact]
        public void TodosOsCamposValidos_NaoDeveRetornarErro()
        {
            var command = new AdicionarSaldoCommand
            {
                ContaCorrenteId = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Credito = 100,
                Debito = 0
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}