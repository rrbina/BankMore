namespace DomainServices.Services.Interfaces
{
    public interface ISegurancaService
    {
        Task<bool> ExisteConta(Guid contaId);
        bool ValidaSenha(string senha, string salt, string senhaHash);
    }
}