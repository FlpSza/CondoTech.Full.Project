using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Unidade : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Bloco { get; set; } = string.Empty;
    public string? Andar { get; set; }
    public decimal AreaTotal { get; set; }
    public int Quartos { get; set; }
    public int Banheiros { get; set; }
    public int Vagas { get; set; }
    public decimal FracaoIdeal { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual ICollection<Morador> Moradores { get; set; } = new List<Morador>();
    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();
}

