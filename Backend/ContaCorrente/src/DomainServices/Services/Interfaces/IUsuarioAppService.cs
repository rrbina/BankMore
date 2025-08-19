using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainServices.Services.Interfaces
{
    public interface IUsuarioAppService
    {
        Task<Guid> CadastrarAsync(string nome, string endereco, string cpf);
    }
}
