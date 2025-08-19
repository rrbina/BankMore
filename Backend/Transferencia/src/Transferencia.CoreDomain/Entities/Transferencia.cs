using System;

namespace Transferencia.CoreDomain.Entities
{
    public class Transferencia
    {
        public Guid Id { get; set; }
        public Guid ContaCorrenteOrigemId { get; set; }
        public Guid ContaCorrenteDestinoId { get; set; }
        public string DataMovimento { get; set; }
        public decimal Valor { get; set; }

        public Transferencia() { }

        public Transferencia(Guid contaOrigemId, Guid contaDestinoId, decimal valor, Guid Id)
        {            
            ContaCorrenteOrigemId = contaOrigemId;
            ContaCorrenteDestinoId = contaDestinoId;
            Valor = valor;
            DataMovimento = DateTime.UtcNow.ToString("dd/MM/yyyy");
            this.Id = Id;
        }
    }
}