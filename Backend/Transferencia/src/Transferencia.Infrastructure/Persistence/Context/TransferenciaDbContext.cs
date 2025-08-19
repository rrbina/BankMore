using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Transferencia.CoreDomain.Entities;
using Entities = Transferencia.CoreDomain.Entities;

namespace Transferencia.Infrastructure.Persistence.Context
{
    public class TransferenciaDbContext : DbContext
    {
        public TransferenciaDbContext(DbContextOptions<TransferenciaDbContext> options)
            : base(options) { }

        public DbSet<Entities.Transferencia> Transferencias { get; set; }
        public DbSet<Idempotencia> Idempotencias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}