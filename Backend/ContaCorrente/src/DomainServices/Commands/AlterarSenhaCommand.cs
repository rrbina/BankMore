using System;
using MediatR;

namespace DomainServices.Commands.Usuario
{
    public class AlterarSenhaCommand : IRequest
    {
        public Guid ContaId { get; set; }
        public string SenhaAtual { get; set; }
        public string NovaSenha { get; set; }
    }
}