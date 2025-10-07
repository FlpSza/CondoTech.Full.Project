using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Assembleia : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataRealizacao { get; set; }
    public string? Local { get; set; }
    public bool Presencial { get; set; }
    public bool Online { get; set; }
    public string? LinkOnline { get; set; }
    public string Status { get; set; } = "Agendada"; // Agendada, EmAndamento, Finalizada, Cancelada
    public string? Ata { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual ICollection<Votacao> Votacoes { get; set; } = new List<Votacao>();
}

