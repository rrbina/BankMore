using MediatR;

namespace DomainServices.Commands
{
    public class LoginContaCorrenteCommand : IRequest<string>
    {
        public string Cpf { get; set; }
        public string NumeroConta { get; set; }
        public string Senha { get; set; }
    }
}