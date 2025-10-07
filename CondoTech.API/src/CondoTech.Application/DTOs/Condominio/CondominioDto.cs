namespace CondoTech.Application.DTOs.Condominio;

public class CondominioDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public int QuantidadeUnidades { get; set; }
    public decimal TaxaCondominio { get; set; }
    public int DiaVencimentoBoleto { get; set; }
    public string Plano { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

