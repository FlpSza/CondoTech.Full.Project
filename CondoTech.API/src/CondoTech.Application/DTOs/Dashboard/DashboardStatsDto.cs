namespace CondoTech.Application.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalUnidades { get; set; }
    public int TotalMoradores { get; set; }
    public decimal ReceitaMensal { get; set; }
    public decimal DespesaMensal { get; set; }
    public decimal SaldoAtual { get; set; }
    public int BoletosVencidos { get; set; }
    public int BoletosPendentes { get; set; }
    public int OcorrenciasAbertas { get; set; }
    public int ReservasPendentes { get; set; }
    public List<ReceitaMensalDto> ReceitaUltimos6Meses { get; set; } = new();
}

public class ReceitaMensalDto
{
    public string Mes { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}

