using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Data.Context;

public class CondoTechDbContext : DbContext
{
    public CondoTechDbContext(DbContextOptions<CondoTechDbContext> options) : base(options)
    {
    }

    public DbSet<Condominio> Condominios { get; set; }
    public DbSet<Unidade> Unidades { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Morador> Moradores { get; set; }
    public DbSet<Boleto> Boletos { get; set; }
    public DbSet<Lancamento> Lancamentos { get; set; }
    public DbSet<ContaBancaria> ContasBancarias { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<AreaComum> AreasComuns { get; set; }
    public DbSet<Ocorrencia> Ocorrencias { get; set; }
    public DbSet<Visitante> Visitantes { get; set; }
    public DbSet<Assembleia> Assembleias { get; set; }
    public DbSet<Votacao> Votacoes { get; set; }
    public DbSet<Documento> Documentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar configurações
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CondoTechDbContext).Assembly);

        // Configurações globais
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // Remover cascade delete por padrão
            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Atualizar automaticamente UpdatedAt
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Modified)
            {
                if (entry.Entity.GetType().GetProperty("UpdatedAt") != null)
                {
                    entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

