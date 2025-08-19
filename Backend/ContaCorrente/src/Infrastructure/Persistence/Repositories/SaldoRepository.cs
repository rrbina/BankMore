using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Persistence.Repositories
{
    [ExcludeFromCodeCoverage]
    public class SaldoRepository : ISaldoRepository
    {
        private readonly ContaCorrenteDbContext _context;

        public SaldoRepository(ContaCorrenteDbContext context)
        {
            _context = context;
        }

        public async Task<Saldo?> ObterPorIdAsync(Guid id)
        {
            return await _context.Saldos
                .Include(s => s.ContaCorrente)
                .Include(s => s.Usuario)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Saldo?> ObterPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.Saldos
                .Include(s => s.ContaCorrente)
                    .ThenInclude(cc => cc.Movimentos)
                .Include(s => s.Usuario)
                .FirstOrDefaultAsync(s => s.UsuarioId == usuarioId);
        }

        public async Task<Saldo?> ObterPorContaCorrenteIdAsync(Guid contaCorrenteId)
        {
            return await _context.Saldos
                .Include(s => s.ContaCorrente)
                    .ThenInclude(cc => cc.Movimentos)
                .Include(s => s.Usuario)
                .FirstOrDefaultAsync(s => s.ContaCorrenteId == contaCorrenteId);
        }

        public async Task AdicionarAsync(Saldo saldo)
        {
            await _context.Saldos.AddAsync(saldo);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Saldo saldo)
        {
            _context.Saldos.Update(saldo);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(Saldo saldo)
        {
            _context.Saldos.Remove(saldo);
            await _context.SaveChangesAsync();
        }
    }
}
