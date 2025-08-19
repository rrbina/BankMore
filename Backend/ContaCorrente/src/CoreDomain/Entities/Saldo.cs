using System;

namespace CoreDomain.Entities
{
    public class Saldo
    {
        public Guid Id { get; set; }
        public Guid ContaCorrenteId { get; set; }
        public Guid UsuarioId { get; set; }

        public decimal Credito { get; set; }
        public decimal Debito { get; set; }

        public virtual ContaCorrente ContaCorrente { get; set; }
        public virtual Usuario Usuario { get; set; }

        public Saldo()
        {
                
        }
    }
}