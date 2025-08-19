using CoreDomain.Enums;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers
{
    public class AtualizarSaldoCommandHandler : IRequestHandler<AtualizarSaldoCommand>
    {
        private readonly ISaldoService _saldoService;

        public AtualizarSaldoCommandHandler(ISaldoService saldoService)
        {
            _saldoService = saldoService;
        }

        public async Task<Unit> Handle(AtualizarSaldoCommand command, CancellationToken cancellationToken)
        {
            try 
            {
                var saldo = await _saldoService.ObterPorUsuarioIdAsync(command.UsuarioId, command.Senha);

                if (saldo == null || saldo?.ContaCorrenteId != command.ContaCorrenteId)
                    return Unit.Value;

                if (command.Valor > 0)
                    saldo.Credito += command.Valor;
                else
                    saldo.Debito -= command.Valor;

                await _saldoService.AtualizarAsync(saldo, command.Senha);
            } 
            catch (Exception e) 
            {
                Guid idRequisicao = Guid.NewGuid();
                Guid idConta = command.ContaCorrenteId;
                decimal valor = command.Valor;
                TipoMovimento tipoMovimento = valor > 0 ? TipoMovimento.Credito : TipoMovimento.Debito;

                await _saldoService.EstornarAsync(idRequisicao, idConta, valor, tipoMovimento);
            }
            

            return Unit.Value;
        }
    }
}
