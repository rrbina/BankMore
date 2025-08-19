using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using DomainServices.Services.Interfaces;

namespace DomainServices.Services
{
    public class IdempotenciaAppService : IIdempotenciaAppService
    {
        private readonly IIdempotenciaRepository _idempotenciaRepository;

        public IdempotenciaAppService(IIdempotenciaRepository idempotenciaRepository)
        {
            _idempotenciaRepository = idempotenciaRepository;
        }

        public async Task RegistrarAsync(Guid chave, string requisicao, string resultado)
        {
            if (await _idempotenciaRepository.ExisteAsync(chave))
                return;

            var idempotencia = new Idempotencia(chave, requisicao, resultado);
            await _idempotenciaRepository.RegistrarAsync(idempotencia);
        }
    }
}