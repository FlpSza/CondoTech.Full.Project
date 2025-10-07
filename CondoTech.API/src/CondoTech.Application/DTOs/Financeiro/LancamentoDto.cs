namespace CondoTech.Application.DTOs.Financeiro;

public class LancamentoDto
{
    public Guid Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Categoria { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataLancamento { get; set; }
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public string? NumeroDocumento { get; set; }
}

public class CreateLancamentoDto
{
    public Guid CondominioId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Categoria { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataVencimento { get; set; }
    public string? NumeroDocumento { get; set; }
}

