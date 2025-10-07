using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Documento : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string TipoDocumento { get; set; } = string.Empty; // Ata, Convenção, Regimento, Contrato, etc
    public string CaminhoArquivo { get; set; } = string.Empty;
    public string NomeArquivo { get; set; } = string.Empty;
    public long TamanhoBytes { get; set; }
    public string TipoMime { get; set; } = string.Empty;
    public bool Publico { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
}

