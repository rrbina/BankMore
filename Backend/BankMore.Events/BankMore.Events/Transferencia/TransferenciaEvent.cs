using CoreDomain.Enums;

namespace BankMore.Events.Transferencia
{
    public class TransferenciaEvent
    {
        public Guid IdRequisicao { get; set; }
        public Guid ContaCorrenteIdOrigem { get; set; }
        public Guid ContaCorrenteIdDestino { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }

        public TipoMovimento TipoMovimento { get; set; }

        public TransferenciaEvent()
        {
                
        }
    }
}
