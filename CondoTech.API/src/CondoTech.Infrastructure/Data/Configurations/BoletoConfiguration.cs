using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Configurations;

public class BoletoConfiguration : IEntityTypeConfiguration<Boleto>
{
    public void Configure(EntityTypeBuilder<Boleto> builder)
    {
        builder.ToTable("Boletos");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.NumeroDocumento)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.Valor)
            .HasPrecision(18, 2);

        builder.Property(b => b.Multa)
            .HasPrecision(18, 2);

        builder.Property(b => b.Juros)
            .HasPrecision(18, 2);

        builder.Property(b => b.Desconto)
            .HasPrecision(18, 2);

        builder.HasIndex(b => b.NumeroDocumento).IsUnique();
        builder.HasIndex(b => new { b.UnidadeId, b.MesReferencia });
    }
}

