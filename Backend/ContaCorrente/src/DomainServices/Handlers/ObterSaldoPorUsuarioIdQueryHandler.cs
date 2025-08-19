using CoreDomain.Entities;
using DomainServices.Queries;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers
{
    public class ObterSaldoPorUsuarioIdQueryHandler : IRequestHandler<ObterSaldoPorUsuarioIdQuery, Saldo>
    {
        private readonly ISaldoService _saldoService;

        public ObterSaldoPorUsuarioIdQueryHandler(ISaldoService saldoService)
        {
            _saldoService = saldoService;
        }

        public async Task<Saldo> Handle(ObterSaldoPorUsuarioIdQuery query, CancellationToken cancellationToken)
        {
            return await _saldoService.ObterPorUsuarioIdAsync(query.UsuarioId, query.Senha);
        }
    }
}
