using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Configurations;

public class UnidadeConfiguration : IEntityTypeConfiguration<Unidade>
{
    public void Configure(EntityTypeBuilder<Unidade> builder)
    {
        builder.ToTable("Unidades");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Numero)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(u => u.Bloco)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(u => u.AreaTotal)
            .HasPrecision(18, 2);

        builder.Property(u => u.FracaoIdeal)
            .HasPrecision(18, 4);

        builder.HasIndex(u => new { u.CondominioId, u.Bloco, u.Numero }).IsUnique();
    }
}

