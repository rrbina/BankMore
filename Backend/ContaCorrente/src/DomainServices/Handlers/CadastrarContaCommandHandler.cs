using System.Threading;
using System.Threading.Tasks;
using BankMore.Events.Utils;
using DomainServices.Commands;
using DomainServices.Services;
using DomainServices.Services.Interfaces;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DomainServices.Handlers
{
    public class CadastrarContaCommandHandler : IRequestHandler<CadastrarContaCommand, Guid>
    {
        private readonly IContaCorrenteAppService _service;

        public CadastrarContaCommandHandler(IContaCorrenteAppService service)
        {
            _service = service;
        }

        public async Task<Guid> Handle(CadastrarContaCommand command, CancellationToken cancellationToken)
        {
            var salt = SHA256Utility.GerarSalt();
            var hash = SHA256Utility.CalcularHash(command.Senha, salt);
            return await _service.CadastrarAsync(command.Nome, command.Endereco, command.Cpf, command.Senha);
        }
    }
}