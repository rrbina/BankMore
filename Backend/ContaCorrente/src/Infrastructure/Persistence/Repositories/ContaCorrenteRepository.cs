using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Persistence.Repositories
{
    [ExcludeFromCodeCoverage]
    public class ContaCorrenteRepository : IContaCorrenteRepository
    {
        private readonly ContaCorrenteDbContext _context;

        public ContaCorrenteRepository(ContaCorrenteDbContext context)
        {
            _context = context;
        }

        public async Task<ContaCorrente?> ObterPorIdAsync(Guid id)
        {
            return await _context.ContasCorrentes
                .Include(c => c.Usuario)
                .Include(c => c.Movimentos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ContaCorrente?> ObterPorNumeroAsync(string numero)
        {
            return await _context.ContasCorrentes
                .Include(c => c.Usuario)
                .Include(c => c.Movimentos)
                .FirstOrDefaultAsync(c => c.Numero == numero);
        }

        public async Task<ContaCorrente?> ObterPorCpfAsync(string cpf)
        {
            return await _context.ContasCorrentes
                .Include(c => c.Usuario)
                .Include(c => c.Movimentos)
                .FirstOrDefaultAsync(c => c.Usuario.Cpf.Valor == cpf);
        }

        public async Task<ContaCorrente?> ObterPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.ContasCorrentes
                .Include(c => c.Usuario)
                .Include(c => c.Movimentos)
                .FirstOrDefaultAsync(c => c.Usuario.Id == usuarioId);
        }


        public async Task AdicionarAsync(ContaCorrente conta)
        {
            await _context.ContasCorrentes.AddAsync(conta);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ContaCorrente conta)
        {
            _context.ContasCorrentes.Update(conta);
            await _context.SaveChangesAsync();
        }
    }
}