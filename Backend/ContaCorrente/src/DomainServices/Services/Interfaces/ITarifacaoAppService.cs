using System.Threading.Tasks;
using BankMore.Events.Tarifa;

namespace DomainServices.Services.Interfaces
{
    public interface ITarifacaoAppService
    {
        Task ProcessarTarifaAsync(TarifaGeradaEvent @event);
    }
}