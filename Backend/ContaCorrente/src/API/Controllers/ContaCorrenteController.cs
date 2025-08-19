using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using System.Threading.Tasks;
using BankMore.Events.Exceptions;
using DomainServices.Commands;
using DomainServices.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ExcludeFromCodeCoverage]
    public class ContaCorrenteController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContaCorrenteController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("movimentar")]
        [Authorize]
        public async Task<IActionResult> Movimentar([FromBody] MovimentarContaCorrenteCommand command)
        {
            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (InvalidOperationException ex) when (ex.Message == "INVALID_ACCOUNT")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_ACCOUNT",
                    Mensagem = "Conta corrente inválida ou não cadastrada."
                });
            }
            catch (InvalidOperationException ex) when (ex.Message == "INACTIVE_ACCOUNT")
            {
                return BadRequest(new
                {
                    Tipo = "INACTIVE_ACCOUNT",
                    Mensagem = "Conta corrente inativa."
                });
            }
            catch (InvalidOperationException ex) when (ex.Message == "INVALID_VALUE")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_VALUE",
                    Mensagem = "O valor da movimentação deve ser maior que zero."
                });
            }
            catch (InvalidOperationException ex) when (ex.Message == "INVALID_TYPE")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_TYPE",
                    Mensagem = "Tipo de movimentação inválido para a operação solicitada."
                });
            }
        }

        [HttpGet("saldo")]
        [Authorize]
        public async Task<IActionResult> ConsultarSaldo([FromQuery] ConsultarSaldoQuery query)
        {
            var resultado = await _mediator.Send(query);

            return Ok(resultado);
        }

        [AllowAnonymous]
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastrarContaCommand request)
        {
            try
            {
                var numeroConta = await _mediator.Send(request);

                return Ok(new { NumeroConta = numeroConta });
            }
            catch (BankMoreException ex) when (ex.Message == "INVALID_DOCUMENT")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_DOCUMENT",
                    Mensagem = "CPF inválido."
                });
            }
        }

        [Authorize]
        [HttpPost("inativar")]
        public async Task<IActionResult> Inativar([FromBody] InativarContaCorrenteCommand command)
        {
            try
            {              
                await _mediator.Send(command);

                return NoContent();
            }
            catch (BankMoreException ex) when (ex.Message == "USER_UNAUTHORIZED")
            {
                return Unauthorized(new
                {
                    Tipo = "USER_UNAUTHORIZED",
                    Mensagem = "Senha incorreta."
                });
            }
            catch (BankMoreException ex) when (ex.Message == "INVALID_ACCOUNT")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_ACCOUNT",
                    Mensagem = "Conta inválida ou inexistente."
                });
            }
        }
    }
}