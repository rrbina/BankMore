using System;

namespace DomainServices.Services.Interfaces
{
    public interface IJwtService
    {
        string GerarToken(Guid contaCorrenteId);
    }
}