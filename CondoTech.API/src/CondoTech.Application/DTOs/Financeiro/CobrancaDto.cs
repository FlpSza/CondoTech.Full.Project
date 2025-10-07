namespace CondoTech.Application.DTOs.Financeiro;

public class CobrancaDto
{
    public Guid CondominioId { get; set; }
    public string MesReferencia { get; set; } = string.Empty;
    public DateTime DataVencimento { get; set; }
    public decimal ValorBase { get; set; }
    public List<Guid>? UnidadesIds { get; set; }
}

