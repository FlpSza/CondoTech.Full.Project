namespace CondoTech.Application.DTOs.Condominio;

public class CreateCondominioDto
{
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public int QuantidadeUnidades { get; set; }
    public decimal TaxaCondominio { get; set; }
    public int DiaVencimentoBoleto { get; set; } = 10;
}

public class UpdateCondominioDto : CreateCondominioDto
{
}

