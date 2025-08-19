using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Transferencia.CoreDomain.Entities;

namespace Transferencia.Infrastructure.Persistence.Mappings
{
    public class IdempotenciaMapping : IEntityTypeConfiguration<Idempotencia>
    {
        public void Configure(EntityTypeBuilder<Idempotencia> builder)
        {
            builder.ToTable("idempotencia", "transferencia");

            builder.HasKey(i => i.Chave);

            builder.Property(i => i.Chave)
                .HasColumnName("chave_idempotencia")
                .HasConversion(
                    g => g.ToString(),
                    s => Guid.Parse(s)
                )
                .HasMaxLength(37)
                .HasColumnType("varchar(37)")
                .IsRequired()
                .HasMaxLength(37);

            builder.Property(i => i.Requisicao)
                .HasColumnName("requisicao")
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(i => i.Resultado)
                .HasColumnName("resultado")
                .HasMaxLength(1000)
                .IsRequired();

        }
    }
}
