using CoreDomain.Entities;
using CoreDomain.Enums;
using CoreDomain.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Persistence.Repositories
{
    [ExcludeFromCodeCoverage]
    public class MovimentoRepository : IMovimentoRepository
    {
        private readonly ContaCorrenteDbContext _context;

        public MovimentoRepository(ContaCorrenteDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Movimento movimento)
        {
            await _context.Movimentos.AddAsync(movimento);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Movimento>> ObterPorContaIdAsync(Guid contaCorrenteId)
        {
            return await _context.Movimentos
                .Include(m => m.ContaCorrente)
                .ThenInclude(c => c.Usuario)
                .Where(m => m.ContaCorrenteId == contaCorrenteId)
                .ToListAsync();
        }

        public async Task<bool> ExisteMovimentoComRequisicaoAsync(Guid contaCorrenteId, Guid idRequisicao)
        {
            return await _context.Movimentos
                .AnyAsync(m => m.ContaCorrenteId == contaCorrenteId && m.IdRequisicao == idRequisicao);
        }

        public async Task<decimal> CalcularSaldoAsync(Guid contaCorrenteId)
        {
            var creditos = await _context.Movimentos
                .Where(m => m.ContaCorrenteId == contaCorrenteId && m.Tipo == TipoMovimento.Credito)
                .SumAsync(m => m.Valor);

            var debitos = await _context.Movimentos
                .Where(m => m.ContaCorrenteId == contaCorrenteId && m.Tipo == TipoMovimento.Debito)
                .SumAsync(m => m.Valor);

            return creditos - debitos;
        }
    }
}