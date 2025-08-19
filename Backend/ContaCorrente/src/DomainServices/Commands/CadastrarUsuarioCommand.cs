using MediatR;

namespace DomainServices.Commands.Usuario
{
    public class CadastrarUsuarioCommand : IRequest<Guid>
    {
        public string Cpf { get; set; }
        public string Endereco { get; set; }
        public string Nome { get; set; }
        public string Senha { get; set; }

        public CadastrarUsuarioCommand() { }

        public CadastrarUsuarioCommand(string cpf, string nome, string endereco)
        {
            Cpf = cpf;
            Nome = nome;
            Endereco = endereco;
        }
    }
}