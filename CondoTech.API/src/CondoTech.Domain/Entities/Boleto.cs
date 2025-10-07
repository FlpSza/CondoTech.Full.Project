using CondoTech.Domain.Entities.Base;
using CondoTech.Domain.Enums;

namespace CondoTech.Domain.Entities;

public class Boleto : AuditableEntity
{
    public Guid UnidadeId { get; set; }
    public Guid CondominioId { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string? CodigoBarras { get; set; }
    public string? LinhaDigitavel { get; set; }
    public decimal Valor { get; set; }
    public decimal? Multa { get; set; }
    public decimal? Juros { get; set; }
    public decimal? Desconto { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public StatusBoleto Status { get; set; }
    public string? PixQrCode { get; set; }
    public string? PixCopiaECola { get; set; }
    public string? GatewayId { get; set; } // ID no gateway de pagamento
    public string MesReferencia { get; set; } = string.Empty; // MM/YYYY
    
    // Relacionamentos
    public virtual Unidade? Unidade { get; set; }
    public virtual Condominio? Condominio { get; set; }
}

