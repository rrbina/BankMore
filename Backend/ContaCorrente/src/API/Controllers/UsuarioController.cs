using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BankMore.Events.Exceptions;
using DomainServices.Commands;
using DomainServices.Commands.Usuario;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/usuario")]
    [ExcludeFromCodeCoverage]
    public class UsuarioController : ControllerBase
    {
        private readonly IMediator _mediator;
        
        public UsuarioController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginContaCorrenteCommand request)
        {
            try
            {
                var token = await _mediator.Send(request);
                return Ok(new { Token = token });
            }
            catch (BankMoreException ex) when (ex.Message == "USER_UNAUTHORIZED")
            {
                return Unauthorized(new
                {
                    Tipo = "USER_UNAUTHORIZED",
                    Mensagem = "Usuário ou senha inválidos."
                });
            }
            catch (BankMoreException ex) when (ex.Message == "INACTIVE_ACCOUNT")
            {
                return Unauthorized(new
                {
                    Tipo = "INACTIVE_ACCOUNT",
                    Mensagem = "A conta corrente está inativa."
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("cadastrar")]
        public async Task<IActionResult> Cadastrar([FromBody] CadastrarUsuarioCommand request)
        {
            try
            {
                var idUsuario = await _mediator.Send(request);

                return Ok(new { idUsuario });
            }
            catch (InvalidOperationException ex) when (ex.Message == "INVALID_DOCUMENT")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_DOCUMENT",
                    Mensagem = "CPF inválido."
                });
            }
        }

        [Authorize]
        [HttpPut("atualizar")]
        public async Task<IActionResult> Cadastrar([FromBody] AtualizarUsuarioCommand request)
        {
            try
            {
                var idUsuario = await _mediator.Send(request);

                return Ok(new { idUsuario });
            }
            catch (InvalidOperationException ex) when (ex.Message == "INVALID_DOCUMENT")
            {
                return BadRequest(new
                {
                    Tipo = "INVALID_DOCUMENT",
                    Mensagem = "CPF inválido."
                });
            }
        }
    }
}