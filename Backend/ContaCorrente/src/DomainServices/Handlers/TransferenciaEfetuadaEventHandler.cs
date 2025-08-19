using System.Threading.Tasks;
using BankMore.Events.Transferencia;
using DomainServices.Services.Interfaces;
using Rebus.Handlers;

namespace DomainServices.Handlers
{
    public class TransferenciaEfetuadaEventHandler : IHandleMessages<EfetuarTransferenciaEvent>
    {
        private readonly ITransferenciaAppService _transferenciaService;

        public TransferenciaEfetuadaEventHandler(ITransferenciaAppService transferenciaService)
        {
            _transferenciaService = transferenciaService;
        }

        public async Task Handle(EfetuarTransferenciaEvent message)
        {
            await _transferenciaService.ValidarTransferenciaAsync(message);
        }
    }
}