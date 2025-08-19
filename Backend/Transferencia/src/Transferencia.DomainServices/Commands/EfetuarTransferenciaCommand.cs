using System;
using MediatR;

namespace Transferencia.DomainServices.Commands
{
    public class EfetuarTransferenciaCommand : IRequest
    {
        public Guid IdRequisicao { get; set; }
        public Guid ContaCorrenteIdOrigem { get; set; }
        public Guid ContaCorrenteIdDestino { get; set; }
        public decimal Valor { get; set; }
        public string Senha { get; set; }
    }
}