using System;
using Xunit;
using DomainServices.Validators;
using DomainServices.Commands.Usuario;
using FluentValidation.TestHelper;

namespace UnitTests.DomainServices.Validators
{
    public class AtualizarUsuarioCommandValidatorTests
    {
        private readonly AtualizarUsuarioCommandValidator _validator;

        public AtualizarUsuarioCommandValidatorTests()
        {
            _validator = new AtualizarUsuarioCommandValidator();
        }

        [Fact]
        public void UsuarioId_Vazio_DeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.Empty,
                Nome = "João",
                Endereco = "Rua 1",
                Cpf = "12345678901"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.UsuarioId)
                  .WithErrorMessage("Id do usuário é obrigatório.");
        }

        [Fact]
        public void Nome_Vazio_DeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "",
                Endereco = "Rua 1",
                Cpf = "12345678901"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Nome)
                  .WithErrorMessage("Nome é obrigatório.");
        }

        [Fact]
        public void Endereco_Vazio_DeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "João",
                Endereco = "",
                Cpf = "12345678901"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Endereco)
                  .WithErrorMessage("Endereço é obrigatório.");
        }

        [Fact]
        public void Cpf_Vazio_DeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "João",
                Endereco = "Rua 1",
                Cpf = ""
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF é obrigatório.");
        }

        [Fact]
        public void Cpf_MenosDeOnzeDigitos_DeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "João",
                Endereco = "Rua 1",
                Cpf = "12345"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF deve conter 11 dígitos.");
        }

        [Fact]
        public void Cpf_ComLetras_DeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "João",
                Endereco = "Rua 1",
                Cpf = "12345abc901"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Cpf)
                  .WithErrorMessage("CPF deve conter apenas números.");
        }

        [Fact]
        public void TodosOsCamposValidos_NaoDeveRetornarErro()
        {
            var command = new AtualizarUsuarioCommand
            {
                UsuarioId = Guid.NewGuid(),
                Nome = "João",
                Endereco = "Rua 1",
                Cpf = "12345678901"
            };

            var result = _validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}