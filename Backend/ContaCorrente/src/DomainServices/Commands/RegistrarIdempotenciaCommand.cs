using MediatR;

namespace DomainServices.Commands
{
    public class RegistrarIdempotenciaCommand : IRequest
    {
        public Guid Chave { get; set; }
        public string Requisicao { get; set; }
        public string Resultado { get; set; }
    }
}