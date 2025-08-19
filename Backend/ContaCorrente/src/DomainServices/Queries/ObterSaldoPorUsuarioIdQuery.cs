using CoreDomain.Entities;
using MediatR;
using System;

namespace DomainServices.Queries
{
    public class ObterSaldoPorUsuarioIdQuery : IRequest<Saldo>
    {
        public string Senha { get; set; }
        public Guid UsuarioId { get; set; }
    }
}
