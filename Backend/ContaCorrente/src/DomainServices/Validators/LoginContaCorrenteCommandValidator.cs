using DomainServices.Commands;
using FluentValidation;

namespace DomainServices.Commands.Validators
{
    public class LoginContaCorrenteCommandValidator : AbstractValidator<LoginContaCorrenteCommand>
    {
        public LoginContaCorrenteCommandValidator()
        {
            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("Senha é obrigatória.");

            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.Cpf) || !string.IsNullOrWhiteSpace(x.NumeroConta))
                .WithMessage("Informe o CPF ou o número da conta.");
        }
    }
}