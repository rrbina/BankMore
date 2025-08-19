using BankMore.Events.Transferencia;
using CoreDomain.Enums;

namespace Transferencia.DomainServices.Services.Interfaces
{
    public interface ITransferenciaAppService
    {        
        Task ProcessarAsync(TransferenciaValidadaEvent message);
        Task EfetuarTransferenciaAsync(Guid idRequisicao, Guid contaOrigemId, 
            Guid contaDestinoId, decimal valor, string senha);        
    }
}