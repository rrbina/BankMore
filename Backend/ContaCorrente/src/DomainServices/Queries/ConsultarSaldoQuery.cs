using MediatR;
using System;

namespace DomainServices.Queries
{
    public class ConsultarSaldoQuery : IRequest<ConsultarSaldoQueryResult>
    {
        public Guid UsuarioId { get; set; }
    }
}