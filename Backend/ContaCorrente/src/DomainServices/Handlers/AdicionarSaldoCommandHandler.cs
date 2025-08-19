using CoreDomain.Entities;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;

namespace DomainServices.Handlers
{
    public class AdicionarSaldoCommandHandler
    {
        private readonly ISaldoService _saldoService;

        public AdicionarSaldoCommandHandler(ISaldoService saldoService)
        {
            _saldoService = saldoService;
        }

        public async Task<Guid> HandleAsync(AdicionarSaldoCommand command)
        {
            var saldo = new Saldo
            {
                Id = Guid.NewGuid(),
                ContaCorrenteId = command.ContaCorrenteId,
                UsuarioId = command.UsuarioId,
                Credito = command.Credito,
                Debito = command.Debito
            };

            await _saldoService.AdicionarAsync(saldo, command.Senha);
            return saldo.Id;
        }
    }
}
