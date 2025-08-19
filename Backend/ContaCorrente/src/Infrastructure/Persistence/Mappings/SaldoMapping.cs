using CoreDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Mappings
{
    [ExcludeFromCodeCoverage]
    public class SaldoMapping : IEntityTypeConfiguration<Saldo>
    {
        public void Configure(EntityTypeBuilder<Saldo> builder)
        {
            builder.ToTable("saldo", "contacorrente");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasColumnName("idsaldo")
                .HasConversion(
                    g => g.ToString(),
                    s => Guid.Parse(s)
                )
                .HasMaxLength(37)
                .HasColumnType("varchar(37)")
                .IsRequired();

            builder.Property(s => s.ContaCorrenteId)
                .HasColumnName("contacorrenteid")
                .IsRequired();

            builder.Property(s => s.UsuarioId)
                .HasColumnName("usuarioid")
                .IsRequired();

            builder.Property(s => s.Credito)
                .HasColumnName("credito")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(s => s.Debito)
                .HasColumnName("debito")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(s => s.ContaCorrente)
                   .WithOne()
                   .HasForeignKey<Saldo>(s => s.ContaCorrenteId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Usuario)
                   .WithOne()
                   .HasForeignKey<Saldo>(s => s.UsuarioId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}