using CoreDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Mappings
{
    [ExcludeFromCodeCoverage]
    public class UsuarioMapping : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("usuario", "contacorrente");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                   .HasColumnName("id");

            builder.Property(u => u.Nome)
                .HasColumnName("nome")
                .IsRequired()
                .HasMaxLength(200);

            builder.OwnsOne(u => u.Cpf, cpf =>
            {
                cpf.Property(c => c.Valor)
                   .HasColumnName("cpf")
                   .IsRequired()
                   .HasMaxLength(11);
            });

            builder
           .HasOne(u => u.ContaCorrente)
           .WithOne(cc => cc.Usuario)
           .HasForeignKey<ContaCorrente>(cc => cc.UsuarioId)
           .OnDelete(DeleteBehavior.Cascade);
        }
    }
}