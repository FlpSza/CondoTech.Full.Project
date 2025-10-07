namespace CondoTech.Application.DTOs.Financeiro;

public class BoletoDto
{
    public Guid Id { get; set; }
    public Guid UnidadeId { get; set; }
    public string NumeroUnidade { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string? LinhaDigitavel { get; set; }
    public decimal Valor { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string Status { get; set; } = string.Empty;
    public string MesReferencia { get; set; } = string.Empty;
    public string? PixQrCode { get; set; }
    public string? PixCopiaECola { get; set; }
}

