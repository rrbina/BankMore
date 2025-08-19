using CoreDomain.Entities;
using CoreDomain.Enums;
using DomainServices.Commands;
using DomainServices.Services.Interfaces;
using MediatR;

namespace DomainServices.Handlers
{
    public class MovimentarContaCorrenteCommandHandler : IRequestHandler<MovimentarContaCorrenteCommand, Saldo?>
    {
        private readonly IMovimentacaoAppService _movimentacaoService;
        private readonly ISaldoService _saldoService;

        public MovimentarContaCorrenteCommandHandler(IMovimentacaoAppService movimentacaoService,
            ISaldoService saldoService)
        {
            _movimentacaoService = movimentacaoService;
            _saldoService = saldoService;
        }

        public async Task<Saldo?> Handle(MovimentarContaCorrenteCommand command, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<TipoMovimento>(command.Tipo, ignoreCase: true, out var tipoEnum))
                throw new InvalidOperationException("INVALID_TYPE");

            try
            {
                await _movimentacaoService.MovimentarAsync(
                    command.IdRequisicao,
                    command.UsuarioId,
                    command.ContaCorrenteId,
                    tipoEnum,
                    command.Valor,
                    command.Senha
                );
            }
            catch (InvalidOperationException e)
            {

            }
            catch(Exception ex)
            {
                Guid idRequisicao = command.IdRequisicao;
                var _saldo = await _saldoService.ObterPorUsuarioIdAsync(command.UsuarioId, command.Senha);
                Guid idConta = _saldo.ContaCorrenteId;
                decimal valor = command.Valor;
                TipoMovimento tipoMovimento = tipoEnum;

                await _saldoService.EstornarAsync(idRequisicao, idConta, valor, tipoMovimento);
            }

            var saldo = await _saldoService.ObterPorUsuarioIdAsync(command.UsuarioId, command.Senha);
            return saldo;
        }
    }
}