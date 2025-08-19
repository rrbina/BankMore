using CoreDomain.Interfaces.Repositories;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using DomainServices.Commands;
using CoreDomain.Entities;
using DomainServices.Services.Interfaces;
using CoreDomain.Enums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DomainServices.Handlers
{
    public class DepositarCommandHandler : IRequestHandler<DepositarCommand, Saldo>
    {
        private readonly ISaldoService _saldoService;

        public DepositarCommandHandler(ISaldoService saldoService)
        {
            _saldoService = saldoService;
        }

        public async Task<Saldo> Handle(DepositarCommand command, CancellationToken cancellationToken)
        {            
            var saldo = await _saldoService.ObterPorContaCorrenteIdAsync(command.ContaId, command.Senha);
            if (saldo is null)
            {
                var newSaldo = new Saldo();

                newSaldo.Id = Guid.NewGuid();
                newSaldo.ContaCorrenteId = command.ContaId;
                newSaldo.UsuarioId = command.UsuarioId;

                await _saldoService.AdicionarAsync(newSaldo, command.Senha);
                saldo = newSaldo;
            }

            saldo.Credito += command.Valor;

            try
            {
                await _saldoService.AtualizarAsync(saldo, command.Senha);
                return saldo;
            }
            catch (Exception e) 
            {
                Guid idRequisicao = Guid.NewGuid();
                Guid idConta = command.ContaId;
                decimal valor = command.Valor;
                TipoMovimento tipoMovimento = TipoMovimento.Credito;

                await _saldoService.EstornarAsync(idRequisicao, idConta, valor, tipoMovimento);
                return saldo;
            }
        }
    }
}