using DomainServices.Commands;
using FluentValidation;

namespace DomainServices.Validators
{
    public class AtualizarSaldoCommandValidator : AbstractValidator<AtualizarSaldoCommand>
    {
        public AtualizarSaldoCommandValidator()
        {
            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("UsuarioId é obrigatório.");

            RuleFor(x => x.ContaCorrenteId)
                .NotEmpty().WithMessage("ContaCorrenteId é obrigatório.");

            RuleFor(x => x.Valor)
                .NotEqual(0).WithMessage("Valor não pode ser zero.");
        }
    }
}
