using CoreDomain.Interfaces.Repositories;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using DomainServices.Commands;
using CoreDomain.Entities;
using static System.Net.Mime.MediaTypeNames;
using DomainServices.Services.Interfaces;
using CoreDomain.Enums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DomainServices.Handlers
{
    public class SacarCommandHandler : IRequestHandler<SacarCommand, Saldo>
    {
        private readonly ISaldoService _saldoService;

        public SacarCommandHandler(ISaldoService saldoService)
        {
            _saldoService = saldoService;
        }

        public async Task<Saldo> Handle(SacarCommand command, CancellationToken cancellationToken)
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
            
            var valorDisponivel = saldo.Credito - saldo.Debito;
            if (command.Valor > valorDisponivel)
                throw new InvalidOperationException("Saldo insuficiente para o saque.");

            saldo.Debito += command.Valor;

            try
            {
                await _saldoService.AtualizarAsync(saldo, command.Senha);
            }
            catch (Exception ex)
            {
                Guid idRequisicao = Guid.NewGuid();
                var _saldo = await _saldoService.ObterPorUsuarioIdAsync(command.UsuarioId, command.Senha);
                Guid idConta = _saldo.ContaCorrenteId;
                decimal valor = command.Valor;
                TipoMovimento tipoMovimento = TipoMovimento.Debito;

                await _saldoService.EstornarAsync(idRequisicao, idConta, valor, tipoMovimento);
            }           

            return saldo;
        }
    }
}