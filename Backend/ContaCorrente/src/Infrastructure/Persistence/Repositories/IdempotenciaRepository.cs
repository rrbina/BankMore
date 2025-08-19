using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    [ExcludeFromCodeCoverage]
    public class IdempotenciaRepository : IIdempotenciaRepository
    {
        private readonly ContaCorrenteDbContext _context;

        public IdempotenciaRepository(ContaCorrenteDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteAsync(Guid chave)
        {
            return await _context.Idempotencias.AnyAsync(i => i.Chave == chave);
        }

        public async Task<Idempotencia?> ObterAsync(Guid chave)
        {
            return await _context.Idempotencias.FirstOrDefaultAsync(i => i.Chave == chave);
        }

        public async Task RegistrarAsync(Idempotencia idempotencia)
        {
            await _context.Idempotencias.AddAsync(idempotencia);
            await _context.SaveChangesAsync();
        }
    }
}