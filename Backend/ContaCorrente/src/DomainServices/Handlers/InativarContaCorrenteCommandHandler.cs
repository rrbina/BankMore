using System.Threading;
using System.Threading.Tasks;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers
{
    public class InativarContaCorrenteCommandHandler : IRequestHandler<InativarContaCorrenteCommand>
    {
        private readonly IContaCorrenteAppService _service;

        public InativarContaCorrenteCommandHandler(IContaCorrenteAppService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(InativarContaCorrenteCommand request, CancellationToken cancellationToken)
        {
            await _service.InativarContaAsync(request.UsuarioId, request.Senha);
            return Unit.Value;
        }
    }
}