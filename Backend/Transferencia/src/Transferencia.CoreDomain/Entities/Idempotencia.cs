using System;

namespace Transferencia.CoreDomain.Entities
{
    public class Idempotencia
    {
        public Guid Chave { get; set; }
        public string Requisicao { get; set; }
        public string Resultado { get; set; }

        public Idempotencia() { }

        public Idempotencia(Guid chave, string requisicao, string resultado)
        {
            Chave = chave;
            Requisicao = requisicao;
            Resultado = resultado;
        }
    }
}