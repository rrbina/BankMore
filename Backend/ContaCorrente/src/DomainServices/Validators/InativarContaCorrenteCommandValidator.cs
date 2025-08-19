using DomainServices.Commands;
using FluentValidation;

namespace DomainServices.Commands.Validators
{
    public class InativarContaCorrenteCommandValidator : AbstractValidator<InativarContaCorrenteCommand>
    {
        public InativarContaCorrenteCommandValidator()
        {
            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("Identificação do usuário é obrigatória.");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("Senha é obrigatória.");
        }
    }
}