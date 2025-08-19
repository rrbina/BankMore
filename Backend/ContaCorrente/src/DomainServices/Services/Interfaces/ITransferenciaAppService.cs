using System.Threading.Tasks;
using BankMore.Events.Transferencia;

namespace DomainServices.Services.Interfaces
{
    public interface ITransferenciaAppService
    {
        Task ValidarTransferenciaAsync(EfetuarTransferenciaEvent @event);
    }
}