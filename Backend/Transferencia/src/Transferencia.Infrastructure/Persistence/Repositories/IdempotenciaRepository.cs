using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transferencia.CoreDomain.Entities;
using Transferencia.CoreDomain.Interfaces.Repositories;
using Transferencia.Infrastructure.Persistence.Context;

namespace Transferencia.Infrastructure.Persistence.Repositories
{
    public class IdempotenciaRepository : IIdempotenciaRepository
    {
        private readonly TransferenciaDbContext _context;

        public IdempotenciaRepository(TransferenciaDbContext context)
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
