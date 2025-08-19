using CoreDomain.Entities;
using DomainServices.Commands;
using DomainServices.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ExcludeFromCodeCoverage]
    public class SaldoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SaldoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize]
        public async Task<Guid> Post([FromBody] AdicionarSaldoCommand command)
        {
            return await _mediator.Send(command);
        }        

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetByUserId(Guid usuarioId)
        {
            var query = new ObterSaldoPorUsuarioIdQuery { UsuarioId = usuarioId };
            var saldo = await _mediator.Send(query);

            if (saldo == null)
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_ACCOUNT",
                    Mensagem = "Conta corrente não encontrada para o usuário informado."
                });
            }

            if (saldo.ContaCorrente == null)
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_ACCOUNT",
                    Mensagem = "A conta corrente associada ao saldo está inconsistente ou não cadastrada."
                });
            }

            if (!saldo.ContaCorrente.Ativo)
            {
                return BadRequest(new
                {
                    Tipo = "INACTIVE_ACCOUNT",
                    Mensagem = "A conta corrente está inativa."
                });
            }

            var valorSaldo = saldo.Credito + saldo.Debito;

            return Ok(new
            {
                NumeroContaCorrente = saldo.ContaCorrente.Numero,
                NomeTitular = saldo.Usuario?.Nome ?? "Desconhecido",
                DataHoraConsulta = DateTime.UtcNow,
                ValorSaldo = valorSaldo
            });
        }

        [HttpPost("depositar")]
        [Authorize]
        public async Task<IActionResult> Depositar([FromBody] DepositarCommand command)
        {
            Saldo saldo;
            try
            {
                saldo = await _mediator.Send(command);
            }
            catch (Exception ex) 
            {
                return BadRequest(new
                {
                    Tipo = ex.Message,
                    Mensagem = "ERRO"
                });
            }

            return Ok(new
            {
                Mensagem = "SUCESSO"
            });
        }

        [HttpPost("sacar")]
        [Authorize]
        public async Task<IActionResult> Sacar([FromBody] SacarCommand command)
        {
            Saldo saldo;
            try
            {
                saldo = await _mediator.Send(command);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Tipo = ex.Message,
                    Mensagem = "ERRO"
                });
            }

            return Ok(new
            {
                Mensagem = "SUCESSO"
            });
        }
    }
}