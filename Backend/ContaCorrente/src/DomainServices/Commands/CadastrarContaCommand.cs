using MediatR;

namespace DomainServices.Commands
{
    public class CadastrarContaCommand : IRequest<Guid>
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public string Cpf { get; set; }
        public string Senha { get; set; }
    }
}