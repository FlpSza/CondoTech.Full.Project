using CondoTech.Domain.Entities.Base;

namespace CondoTech.Domain.Entities;

public class Condominio : AuditableEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    // Endereço
    public string Cep { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    
    // Configurações
    public int QuantidadeUnidades { get; set; }
    public decimal TaxaCondominio { get; set; }
    public int DiaVencimentoBoleto { get; set; }
    public decimal MultaAtraso { get; set; }
    public decimal JurosDiario { get; set; }
    
    // Plano
    public string Plano { get; set; } = "Free"; // Free, Basic, Premium
    public DateTime? PlanoValidoAte { get; set; }
    
    // Relacionamentos
    public virtual ICollection<Unidade> Unidades { get; set; } = new List<Unidade>();
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    public virtual ICollection<AreaComum> AreasComuns { get; set; } = new List<AreaComum>();
    public virtual ICollection<ContaBancaria> ContasBancarias { get; set; } = new List<ContaBancaria>();
    public virtual ICollection<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();
}

