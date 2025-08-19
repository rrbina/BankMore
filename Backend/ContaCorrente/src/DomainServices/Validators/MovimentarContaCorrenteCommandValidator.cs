using DomainServices.Commands;
using FluentValidation;

namespace DomainServices.Commands.Validators
{
    public class MovimentarContaCorrenteCommandValidator : AbstractValidator<MovimentarContaCorrenteCommand>
    {
        public MovimentarContaCorrenteCommandValidator()
        {
            RuleFor(x => x.IdRequisicao)
                .NotEmpty().WithMessage("Id da requisição é obrigatório");

            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("Id do usuário é obrigatório");

            RuleFor(x => x.Valor)
                .GreaterThan(0).WithMessage("Valor deve ser maior que zero");

            RuleFor(x => x.Tipo)
                .NotEmpty().WithMessage("Tipo é obrigatório")
                .Must(t => t == "C" || t == "D")
                .WithMessage("Tipo deve ser 'C' para crédito ou 'D' para débito");
        }
    }
}