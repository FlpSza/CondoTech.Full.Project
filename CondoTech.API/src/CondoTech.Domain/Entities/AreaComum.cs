using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class AreaComum : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int CapacidadeMaxima { get; set; }
    public decimal? TaxaReserva { get; set; }
    public TimeSpan HorarioInicio { get; set; }
    public TimeSpan HorarioFim { get; set; }
    public int IntervaloMinutos { get; set; } = 60;
    public bool RequerAprovacao { get; set; }
    public bool Ativo { get; set; } = true;
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}

