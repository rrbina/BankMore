using System;
using System.Threading;
using System.Threading.Tasks;
using CoreDomain.Interfaces.Repositories;
using MediatR;

namespace DomainServices.Queries
{
    public class ConsultarSaldoQueryHandler : IRequestHandler<ConsultarSaldoQuery, ConsultarSaldoQueryResult>
    {
        private readonly IContaCorrenteRepository _contaRepo;
        private readonly IMovimentoRepository _movRepo;

        public ConsultarSaldoQueryHandler(
            IContaCorrenteRepository contaRepo,
            IMovimentoRepository movRepo)
        {
            _contaRepo = contaRepo;
            _movRepo = movRepo;
        }

        public async Task<ConsultarSaldoQueryResult> Handle(ConsultarSaldoQuery request, CancellationToken cancellationToken)
        {
            var conta = await _contaRepo.ObterPorIdAsync(request.UsuarioId);
            if (conta == null)
                throw new InvalidOperationException("INVALID_ACCOUNT");

            if (!conta.Ativo)
                throw new InvalidOperationException("INACTIVE_ACCOUNT");

            var saldo = await _movRepo.CalcularSaldoAsync(conta.Id);

            return new ConsultarSaldoQueryResult
            {
                NumeroConta = conta.Numero,
                NomeTitular = conta.Usuario.Nome,
                DataConsulta = DateTime.UtcNow,
                Saldo = saldo
            };
        }
    }
}