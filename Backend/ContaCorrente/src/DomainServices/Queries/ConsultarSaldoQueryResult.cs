using System;

namespace DomainServices.Queries
{
    public class ConsultarSaldoQueryResult
    {
        public string NumeroConta { get; set; }
        public string NomeTitular { get; set; }
        public DateTime DataConsulta { get; set; }
        public decimal Saldo { get; set; }
    }
}