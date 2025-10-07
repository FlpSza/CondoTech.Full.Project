using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Configurations;

public class CondominioConfiguration : IEntityTypeConfiguration<Condominio>
{
    public void Configure(EntityTypeBuilder<Condominio> builder)
    {
        builder.ToTable("Condominios");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Cnpj)
            .IsRequired()
            .HasMaxLength(18);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.TaxaCondominio)
            .HasPrecision(18, 2);

        builder.Property(c => c.MultaAtraso)
            .HasPrecision(18, 2);

        builder.Property(c => c.JurosDiario)
            .HasPrecision(18, 2);

        builder.HasMany(c => c.Unidades)
            .WithOne(u => u.Condominio)
            .HasForeignKey(u => u.CondominioId);

        builder.HasIndex(c => c.Cnpj).IsUnique();
    }
}

