using CondoTech.Domain.Entities.Base;
using CondoTech.Domain.Enums;

namespace CondoTech.Domain.Entities;

public class Reserva : AuditableEntity
{
    public Guid AreaComumId { get; set; }
    public Guid UnidadeId { get; set; }
    public Guid MoradorId { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public StatusReserva Status { get; set; }
    public string? Observacoes { get; set; }
    public decimal? ValorTaxa { get; set; }
    public bool TaxaPaga { get; set; }
    
    // Relacionamentos
    public virtual AreaComum? AreaComum { get; set; }
    public virtual Unidade? Unidade { get; set; }
    public virtual Morador? Morador { get; set; }
}

