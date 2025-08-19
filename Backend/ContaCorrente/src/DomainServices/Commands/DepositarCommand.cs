using CoreDomain.Entities;
using MediatR;
using System;

namespace DomainServices.Commands
{
    public class DepositarCommand : IRequest<Saldo>
    {
        public Guid ContaId { get; set; }
        public Guid UsuarioId { get; set; }
        public decimal Valor { get; set; }
        public string Senha { get; set; }
    }
}