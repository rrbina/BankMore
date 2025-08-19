using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Entities = Transferencia.CoreDomain.Entities;

namespace Transferencia.Infrastructure.Persistence.Mappings
{
    public class TransferenciaMapping : IEntityTypeConfiguration<Entities.Transferencia>
    {
        public void Configure(EntityTypeBuilder<Entities.Transferencia> builder)
        {
            builder.ToTable("transferencia", "transferencia");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                .HasColumnName("idtransferencia")
                .HasConversion(g => g.ToString(), s => Guid.Parse(s))
                .HasColumnType("varchar(37)")
                .HasMaxLength(37)
                .IsRequired();

            builder.Property(t => t.ContaCorrenteOrigemId)
                .HasColumnName("idcontacorrente_origem")
                .HasConversion(g => g.ToString(), s => Guid.Parse(s))
                .HasColumnType("varchar(37)")
                .HasMaxLength(37)
                .IsRequired();

            builder.Property(t => t.ContaCorrenteDestinoId)
                .HasColumnName("idcontacorrente_destino")
                .HasConversion(g => g.ToString(), s => Guid.Parse(s))
                .HasColumnType("varchar(37)")
                .HasMaxLength(37)
                .IsRequired();

            builder.Property(t => t.DataMovimento)
                .HasColumnName("datamovimento")
                .HasMaxLength(25)
                .IsRequired();

            builder.Property(t => t.Valor)
                .HasColumnName("valor")
                .HasColumnType("decimal(18,2)")
                .IsRequired();
        }
    }
}