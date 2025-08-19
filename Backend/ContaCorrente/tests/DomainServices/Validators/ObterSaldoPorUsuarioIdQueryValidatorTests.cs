using System;
using Xunit;
using FluentValidation.TestHelper;
using DomainServices.Queries;
using DomainServices.Validators;

namespace UnitTests.DomainServices.Validators
{
    public class ObterSaldoPorUsuarioIdQueryValidatorTests
    {
        private readonly ObterSaldoPorUsuarioIdQueryValidator _validator;

        public ObterSaldoPorUsuarioIdQueryValidatorTests()
        {
            _validator = new ObterSaldoPorUsuarioIdQueryValidator();
        }

        [Fact]
        public void UsuarioId_Vazio_DeveRetornarErro()
        {
            var query = new ObterSaldoPorUsuarioIdQuery
            {
                UsuarioId = Guid.Empty,
                Senha = "senha123"
            };

            var result = _validator.TestValidate(query);

            result.ShouldHaveValidationErrorFor(q => q.UsuarioId)
                  .WithErrorMessage("UsuarioId é obrigatório.");
        }

        [Fact]
        public void UsuarioId_Preenchido_NaoDeveRetornarErro()
        {
            var query = new ObterSaldoPorUsuarioIdQuery
            {
                UsuarioId = Guid.NewGuid(),
                Senha = "senha123"
            };

            var result = _validator.TestValidate(query);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}