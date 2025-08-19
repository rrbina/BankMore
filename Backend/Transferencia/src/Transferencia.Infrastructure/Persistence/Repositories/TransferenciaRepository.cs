using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Transferencia.CoreDomain.Entities;
using Transferencia.CoreDomain.Interfaces.Repositories;
using Transferencia.Infrastructure.Persistence.Context;
using Entities = Transferencia.CoreDomain.Entities;

namespace Transferencia.Infrastructure.Persistence.Repositories
{
    public class TransferenciaRepository : ITransferenciaRepository
    {
        private readonly TransferenciaDbContext _context;

        public TransferenciaRepository(TransferenciaDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Entities.Transferencia transferencia)
        {
            await _context.Transferencias.AddAsync(transferencia);
            await _context.SaveChangesAsync();
        }

        public async Task<Entities.Transferencia?> ObterPorIdAsync(Guid idTransferencia)
        {
            return await _context.Transferencias.FirstOrDefaultAsync(t => t.Id == idTransferencia);
        }
    }
}