using CoreDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Persistence.Mappings
{
    [ExcludeFromCodeCoverage]
    public class MovimentoMapping : IEntityTypeConfiguration<Movimento>
    {
        public void Configure(EntityTypeBuilder<Movimento> builder)
        {
            builder.ToTable("movimento", "contacorrente");

            builder.HasKey(m => m.Id);
            builder.Property(i => i.Id)
                .HasColumnName("idmovimento")
                .HasConversion(
                    g => g.ToString(),
                    s => Guid.Parse(s)
                )
                .HasMaxLength(37)
                .HasColumnType("varchar(37)")
                .IsRequired()
                .HasMaxLength(37);

            builder.Property(m => m.ContaCorrenteId)
                .HasColumnName("idcontacorrente")
                .HasConversion(
                    g => g.ToString(),
                    s => Guid.Parse(s)
                )
                .HasMaxLength(37)
                .HasColumnType("varchar(37)")
                .IsRequired()
                .HasMaxLength(37);

            builder.Property(m => m.DataMovimento)
                .HasColumnName("datamovimento")
                .IsRequired()
                .HasMaxLength(25);

            builder.Property(m => m.Tipo)
                 .HasColumnName("tipomovimento")
                .IsRequired()
                .HasMaxLength(1);

            builder.Property(m => m.Valor)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder
            .HasOne(m => m.ContaCorrente)
            .WithMany(cc => cc.Movimentos)
            .HasForeignKey(m => m.ContaCorrenteId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}