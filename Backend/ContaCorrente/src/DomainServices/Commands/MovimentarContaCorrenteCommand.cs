using CoreDomain.Entities;
using MediatR;
using System;

namespace DomainServices.Commands
{
    public class MovimentarContaCorrenteCommand : IRequest<Saldo?>
    {
        public Guid IdRequisicao { get; set; }
        public string Tipo { get; set; }
        public decimal Valor { get; set; }
        public Guid? ContaCorrenteId { get; set; }
        public Guid UsuarioId { get; set; }
        public string Senha { get; set; }
    }
}