using CondoTech.Domain.Entities.Base;
using CondoTech.Domain.Enums;

namespace CondoTech.Domain.Entities;

public class Ocorrencia : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public Guid? UnidadeId { get; set; }
    public Guid MoradorId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Categoria { get; set; }
    public StatusOcorrencia Status { get; set; }
    public string? Prioridade { get; set; } // Baixa, Média, Alta
    public DateTime? DataResolucao { get; set; }
    public string? Resolucao { get; set; }
    public Guid? ResolvidoPor { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual Unidade? Unidade { get; set; }
    public virtual Morador? Morador { get; set; }
    public virtual Usuario? UsuarioResolucao { get; set; }
}

