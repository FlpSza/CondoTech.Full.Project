using CondoTech.Domain.Entities.Base;
using CondoTech.Domain.Enums;

namespace CondoTech.Domain.Entities;

public class Lancamento : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public TipoLancamento Tipo { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Categoria { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataLancamento { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string? Observacoes { get; set; }
    public string? NumeroDocumento { get; set; }
    public Guid? ContaBancariaId { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual ContaBancaria? ContaBancaria { get; set; }
}

