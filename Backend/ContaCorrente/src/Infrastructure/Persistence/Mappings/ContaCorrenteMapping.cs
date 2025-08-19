using CoreDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Mappings
{
    [ExcludeFromCodeCoverage]
    public class ContaCorrenteMapping : IEntityTypeConfiguration<ContaCorrente>
    {
        public void Configure(EntityTypeBuilder<ContaCorrente> builder)
        {
            builder.ToTable("contacorrente", "contacorrente");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                .HasColumnName("idcontacorrente")
                .HasConversion(
                    g => g.ToString(),       
                    s => Guid.Parse(s)      
                )
                .HasMaxLength(37)
                .HasColumnType("varchar(37)")
                .IsRequired()
                .HasMaxLength(37);                   

            builder.Property(c => c.Numero)
                    .HasColumnName("numero")
                    .IsRequired()
                    .HasMaxLength(10);

            builder.Property(u => u.SenhaHash)
                   .HasColumnName("senha")
                   .IsRequired();

            builder.Property(u => u.Salt)
                   .HasColumnName("salt")
                   .IsRequired();

            builder.Property(c => c.Ativo)
                   .HasColumnName("ativo")
                   .IsRequired();

            builder.Property(c => c.UsuarioId)
                   .HasColumnName("usuarioid");

            builder.Ignore(cc => cc.UsuarioId);

            builder
            .HasOne(cc => cc.Usuario)
            .WithOne(u => u.ContaCorrente)
            .OnDelete(DeleteBehavior.Cascade);

            builder
            .HasMany(cc => cc.Movimentos)
            .WithOne(m => m.ContaCorrente)
            .HasForeignKey(m => m.ContaCorrenteId)
            .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
