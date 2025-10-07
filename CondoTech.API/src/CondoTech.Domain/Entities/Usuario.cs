using CondoTech.Domain.Entities.Base;
using CondoTech.Domain.Enums;

namespace CondoTech.Domain.Entities;

public class Usuario : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Cpf { get; set; }
    public TipoUsuario Tipo { get; set; }
    public DateTime? UltimoAcesso { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
}

