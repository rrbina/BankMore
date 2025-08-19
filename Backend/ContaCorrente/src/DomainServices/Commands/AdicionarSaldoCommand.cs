using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainServices.Commands
{
    public class AdicionarSaldoCommand : IRequest<Guid>
    {
        public Guid ContaCorrenteId { get; set; }
        public Guid UsuarioId { get; set; }
        public decimal Credito { get; set; }
        public decimal Debito { get; set; }
        public string Senha { get; set; }
    }
}
