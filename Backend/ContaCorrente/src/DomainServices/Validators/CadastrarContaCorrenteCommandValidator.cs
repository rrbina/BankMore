using DomainServices.Commands;
using FluentValidation;
using CoreDomain.ValueObjects;

namespace DomainServices.Validators
{
    public class CadastrarContaCorrenteCommandValidator : AbstractValidator<CadastrarContaCommand>
    {
        public CadastrarContaCorrenteCommandValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório");

            RuleFor(x => x.Cpf)
                .NotEmpty().WithMessage("CPF é obrigatório")
                .Must(CpfEhValido).WithMessage("CPF inválido");

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage("Senha é obrigatória");
        }

        private bool CpfEhValido(string cpf)
        {
            try
            {
                var _ = new CPF(cpf);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}