using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Votacao : AuditableEntity
{
    public Guid AssembleiaId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string TipoVotacao { get; set; } = "SimNao"; // SimNao, Multipla
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public bool Finalizada { get; set; }
    public string? Resultado { get; set; }
    
    // Relacionamentos
    public virtual Assembleia? Assembleia { get; set; }
}

