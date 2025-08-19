using DomainServices.Commands;
using FluentValidation;

namespace DomainServices.Validators
{
    public class AdicionarSaldoCommandValidator : AbstractValidator<AdicionarSaldoCommand>
    {
        public AdicionarSaldoCommandValidator()
        {
            RuleFor(x => x.ContaCorrenteId)
                .NotEmpty().WithMessage("ContaCorrenteId é obrigatório.");

            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("UsuarioId é obrigatório.");

            RuleFor(x => x.Credito)
                .GreaterThanOrEqualTo(0).WithMessage("Credito não pode ser negativo.");

            RuleFor(x => x.Debito)
                .GreaterThanOrEqualTo(0).WithMessage("Debito não pode ser negativo.");
        }
    }
}
