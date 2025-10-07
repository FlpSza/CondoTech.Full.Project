namespace CondoTech.Application.DTOs.Reserva;

public class ReservaDto
{
    public Guid Id { get; set; }
    public Guid AreaComumId { get; set; }
    public string NomeAreaComum { get; set; } = string.Empty;
    public Guid UnidadeId { get; set; }
    public string NumeroUnidade { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? ValorTaxa { get; set; }
    public bool TaxaPaga { get; set; }
}

public class CreateReservaDto
{
    public Guid AreaComumId { get; set; }
    public Guid UnidadeId { get; set; }
    public Guid MoradorId { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public string? Observacoes { get; set; }
}

