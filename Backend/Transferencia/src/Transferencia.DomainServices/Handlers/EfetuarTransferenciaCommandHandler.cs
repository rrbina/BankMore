using MediatR;
using Transferencia.DomainServices.Commands;
using Transferencia.DomainServices.Services.Interfaces;

namespace Transferencia.DomainServices.Handlers
{
    public class EfetuarTransferenciaCommandHandler : IRequestHandler<EfetuarTransferenciaCommand>
    {
        private readonly ITransferenciaAppService _service;

        public EfetuarTransferenciaCommandHandler(ITransferenciaAppService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(EfetuarTransferenciaCommand request, CancellationToken cancellationToken)
        {
            await _service.EfetuarTransferenciaAsync(
                request.IdRequisicao,
                request.ContaCorrenteIdOrigem,
                request.ContaCorrenteIdDestino,
                request.Valor, 
                request.Senha
            );

            return Unit.Value;
        }
    }
}