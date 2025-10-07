using CondoTech.Domain.Entities;
using CondoTech.Domain.Enums;
using CondoTech.Infrastructure.Data.Context;
using CondoTech.Infrastructure.Identity;

namespace CondoTech.Infrastructure.Data.Seed;

public class DataSeeder
{
    private readonly CondoTechDbContext _context;
    private readonly PasswordHasher _passwordHasher;

    public DataSeeder(CondoTechDbContext context, PasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync()
    {
        // Verificar se já existe dados
        if (_context.Condominios.Any())
            return;

        // Criar condomínio de exemplo
        var condominio = new Condominio
        {
            Id = Guid.NewGuid(),
            Nome = "Condomínio Exemplo",
            Cnpj = "12.345.678/0001-90",
            Telefone = "(11) 98765-4321",
            Email = "contato@condominioexemplo.com.br",
            Cep = "01310-100",
            Logradouro = "Av. Paulista",
            Numero = "1000",
            Bairro = "Bela Vista",
            Cidade = "São Paulo",
            Estado = "SP",
            QuantidadeUnidades = 50,
            TaxaCondominio = 450.00m,
            DiaVencimentoBoleto = 10,
            MultaAtraso = 2.00m,
            JurosDiario = 0.033m,
            Plano = "Premium"
        };

        _context.Condominios.Add(condominio);

        // Criar usuário admin
        var admin = new Usuario
        {
            Id = Guid.NewGuid(),
            CondominioId = condominio.Id,
            Nome = "Administrador",
            Email = "admin@condotech.app",
            PasswordHash = _passwordHasher.HashPassword("admin123"),
            Tipo = TipoUsuario.Admin
        };

        _context.Usuarios.Add(admin);

        await _context.SaveChangesAsync();
    }
}

