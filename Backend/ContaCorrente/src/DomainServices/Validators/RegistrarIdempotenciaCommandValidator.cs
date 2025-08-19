using DomainServices.Commands;
using FluentValidation;

namespace DomainServices.Commands.Validators
{
    public class RegistrarIdempotenciaCommandValidator : AbstractValidator<RegistrarIdempotenciaCommand>
    {
        public RegistrarIdempotenciaCommandValidator()
        {
            RuleFor(x => x.Chave)
                .NotEmpty().WithMessage("A chave é obrigatória.")
                .WithMessage("A chave deve ter no máximo 37 caracteres.");

            RuleFor(x => x.Requisicao)
                .NotEmpty().WithMessage("A requisição é obrigatória.");

            RuleFor(x => x.Resultado)
                .NotEmpty().WithMessage("O resultado é obrigatório.");
        }
    }
}