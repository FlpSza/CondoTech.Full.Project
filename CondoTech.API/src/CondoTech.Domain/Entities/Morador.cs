using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Morador : AuditableEntity
{
    public Guid UnidadeId { get; set; }
    public Guid? UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public DateTime? DataNascimento { get; set; }
    public bool Proprietario { get; set; }
    public DateTime DataMudanca { get; set; }
    public DateTime? DataSaida { get; set; }
    
    // Relacionamentos
    public virtual Unidade? Unidade { get; set; }
    public virtual Usuario? Usuario { get; set; }
}

