using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Visitante : AuditableEntity
{
    public Guid CondominioId { get; set; }
    public Guid UnidadeId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Documento { get; set; }
    public string? Telefone { get; set; }
    public DateTime DataEntrada { get; set; }
    public DateTime? DataSaida { get; set; }
    public string? Veiculo { get; set; }
    public string? Placa { get; set; }
    public string? Observacoes { get; set; }
    public Guid? AutorizadoPor { get; set; }
    
    // Relacionamentos
    public virtual Condominio? Condominio { get; set; }
    public virtual Unidade? Unidade { get; set; }
    public virtual Morador? AutorizadoPorMorador { get; set; }
}

