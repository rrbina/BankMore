namespace BankMore.Events.Tarifa
{
    public class TarifaGeradaEvent
    {
        public Guid IdTarifa { get; set; }
        public Guid ContaCorrenteId { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }

        public TarifaGeradaEvent()
        {
                
        }
    }
}