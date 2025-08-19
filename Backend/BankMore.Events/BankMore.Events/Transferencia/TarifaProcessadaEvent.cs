using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankMore.Events.Transferencia
{
    public class TarifaProcessadaEvent
    {
        public Guid ContaCorrenteId { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }

        public TarifaProcessadaEvent()
        {
                
        }
    }
}
