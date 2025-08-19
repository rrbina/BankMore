using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainServices.Commands
{
    public class AtualizarSaldoCommand : IRequest
    {
        public Guid UsuarioId { get; set; }
        public Guid ContaCorrenteId { get; set; }
        public decimal Valor { get; set; }
        public string Senha { get; set; }
    }
}
