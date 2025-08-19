using System.Threading.Tasks;
using BankMore.Events.Tarifa;
using DomainServices.Services.Interfaces;
using Rebus.Handlers;

namespace DomainServices.Handlers
{
    public class TarifaGeradaEventHandler : IHandleMessages<TarifaGeradaEvent>
    {
        private readonly ITarifacaoAppService _tarifacaoAppService;

        public TarifaGeradaEventHandler(ITarifacaoAppService tarifacaoAppService)
        {
            _tarifacaoAppService = tarifacaoAppService;
        }

        public async Task Handle(TarifaGeradaEvent message)
        {
            await _tarifacaoAppService.ProcessarTarifaAsync(message);
        }
    }
}