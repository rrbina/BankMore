using System;

namespace BankMore.Events.Transferencia
{
    public class TransferenciaValidadaEvent : TransferenciaEvent
    {
        public string message { get; set; }
        public TransferenciaValidadaEvent() : base()
        {
                
        }
    }
}