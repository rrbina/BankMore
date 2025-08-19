namespace BankMore.Events.Transferencia
{
    public class EfetuarTransferenciaEvent : TransferenciaEvent
    {
        public string Senha { get; set; }
        public EfetuarTransferenciaEvent(): base()
        {
                
        }
    }
}