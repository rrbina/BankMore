using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using CoreDomain.Entities;
using CoreDomain.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    [ExcludeFromCodeCoverage]
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ContaCorrenteDbContext _context;

        public UsuarioRepository(ContaCorrenteDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<Usuario> ObterPorCpfAsync(string cpf)
        {
            return await _context.Usuarios
                .Include(u => u.ContaCorrente)
                    .ThenInclude(cc => cc.Movimentos)
                .FirstOrDefaultAsync(u => u.Cpf.Valor == cpf);

        }

        public async Task<Usuario> ObterPorIdAsync(Guid id)
        {
            return await _context.Usuarios
                .Include(u => u.ContaCorrente)
                    .ThenInclude(cc => cc.Movimentos)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }
    }
}