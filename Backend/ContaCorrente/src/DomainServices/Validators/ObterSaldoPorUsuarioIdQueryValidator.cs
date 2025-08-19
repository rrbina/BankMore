using DomainServices.Queries;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainServices.Validators
{
    public class ObterSaldoPorUsuarioIdQueryValidator : AbstractValidator<ObterSaldoPorUsuarioIdQuery>
    {
        public ObterSaldoPorUsuarioIdQueryValidator()
        {
            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("UsuarioId é obrigatório.");
        }
    }
}
