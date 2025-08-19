using CoreDomain.Enums;
using System;

namespace CoreDomain.Entities
{
    public class Movimento
    {
        public Guid Id { get; set; }
        public Guid ContaCorrenteId { get; set; }
        public decimal Valor { get; set; }
        public TipoMovimento Tipo { get; set; }
        public string DataMovimento { get; set; }
        public Guid IdRequisicao { get; set; }

        public virtual ContaCorrente ContaCorrente { get; private set; }

        protected Movimento() { }

        public Movimento(Guid contaCorrenteId, decimal valor, TipoMovimento tipo, Guid idRequisicao)
        {
            Id = Guid.NewGuid();
            ContaCorrenteId = contaCorrenteId;
            Valor = valor;
            Tipo = tipo;
            IdRequisicao = idRequisicao;
            DataMovimento = DateTime.UtcNow.ToString("dd/MM/yyyy");
        }
    }
}