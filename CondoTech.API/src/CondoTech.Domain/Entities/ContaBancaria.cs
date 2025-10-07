using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class ContaBancaria : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public string Banco { get; set; } = string.Empty;
    public string Agencia { get; set; } = string.Empty;
    public string Conta { get; set; } = string.Empty;
    public string? Digito { get; set; }
    public string TipoConta { get; set; } = "Corrente"; // Corrente, Poupança
    public decimal SaldoAtual { get; set; }
    public bool Principal { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual ICollection<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();
}

