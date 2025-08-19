using DomainServices.Commands.Usuario;
using FluentValidation;

namespace DomainServices.Validators.Usuario
{
    public class AlterarSenhaCommandValidator : AbstractValidator<AlterarSenhaCommand>
    {
        public AlterarSenhaCommandValidator()
        {
            RuleFor(x => x.SenhaAtual)
                .NotEmpty().WithMessage("A senha atual é obrigatória.");

            RuleFor(x => x.NovaSenha)
                .NotEmpty().WithMessage("A nova senha é obrigatória.")
                .MinimumLength(6).WithMessage("A nova senha deve conter no mínimo 6 caracteres.");
        }
    }
}