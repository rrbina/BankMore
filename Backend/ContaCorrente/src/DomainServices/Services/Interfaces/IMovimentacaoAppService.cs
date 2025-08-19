using CoreDomain.Entities;
using CoreDomain.Enums;
using System;
using System.Threading.Tasks;

namespace DomainServices.Services.Interfaces
{
    public interface IMovimentacaoAppService
    {
        Task MovimentarAsync(Guid idRequisicao, Guid usuarioId, Guid? contaDestinoId, 
            TipoMovimento tipo, decimal valor, string senha);
    }
}