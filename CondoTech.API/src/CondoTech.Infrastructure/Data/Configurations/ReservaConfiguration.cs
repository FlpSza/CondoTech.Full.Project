using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ValorTaxa)
            .HasPrecision(18, 2);

        builder.HasIndex(r => new { r.AreaComumId, r.DataInicio, r.DataFim });
    }
}

