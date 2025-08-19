using MediatR;
using System;

namespace DomainServices.Commands
{
    public class InativarContaCorrenteCommand : IRequest
    {
        public Guid UsuarioId { get; set; }
        public string Senha { get; set; }
    }
}