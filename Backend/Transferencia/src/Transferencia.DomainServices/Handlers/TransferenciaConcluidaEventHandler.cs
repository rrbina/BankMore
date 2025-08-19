using System.Threading.Tasks;
using BankMore.Events.Transferencia;
using Rebus.Handlers;
using Transferencia.DomainServices.Services.Interfaces;

namespace DomainServices.Handlers
{
    public class TransferenciaConcluidaEventHandler : IHandleMessages<TransferenciaValidadaEvent>
    {
        private readonly ITransferenciaAppService _appService;

        public TransferenciaConcluidaEventHandler(ITransferenciaAppService appService)
        {
            _appService = appService;
        }

        public async Task Handle(TransferenciaValidadaEvent message)
        {
            await _appService.ProcessarAsync(message);
        }
    }
}