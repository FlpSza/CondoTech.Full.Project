using CondoTech.Application.DTOs.Condominio;
using CondoTech.Application.DTOs.Dashboard;
using CondoTech.Application.Services.Interfaces;
using CondoTech.Infrastructure.Repositories.Interfaces;
using CondoTech.Domain.Entities;

namespace CondoTech.Application.Services.Implementations;

public class CondominioService : ICondominioService
{
    private readonly ICondominioRepository _condominioRepository;

    public CondominioService(ICondominioRepository condominioRepository)
    {
        _condominioRepository = condominioRepository;
    }

    public async Task<IEnumerable<CondominioDto>> GetAllAsync()
    {
        var condominios = await _condominioRepository.GetAllAsync();
        return condominios.Select(MapToDto);
    }

    public async Task<CondominioDto?> GetByIdAsync(Guid id)
    {
        var condominio = await _condominioRepository.GetByIdAsync(id);
        return condominio != null ? MapToDto(condominio) : null;
    }

    public async Task<CondominioDto> CreateAsync(CreateCondominioDto dto)
    {
        var condominio = new Condominio
        {
            Nome = dto.Nome,
            Cnpj = dto.Cnpj,
            Telefone = dto.Telefone,
            Email = dto.Email,
            Cep = dto.Cep,
            Logradouro = dto.Logradouro,
            Numero = dto.Numero,
            Complemento = dto.Complemento,
            Bairro = dto.Bairro,
            Cidade = dto.Cidade,
            Estado = dto.Estado,
            QuantidadeUnidades = dto.QuantidadeUnidades,
            TaxaCondominio = dto.TaxaCondominio,
            DiaVencimentoBoleto = dto.DiaVencimentoBoleto
        };

        await _condominioRepository.AddAsync(condominio);
        return MapToDto(condominio);
    }

    public async Task UpdateAsync(Guid id, UpdateCondominioDto dto)
    {
        var condominio = await _condominioRepository.GetByIdAsync(id);
        if (condominio == null)
            throw new KeyNotFoundException("Condomínio não encontrado");

        condominio.Nome = dto.Nome;
        condominio.Cnpj = dto.Cnpj;
        condominio.Telefone = dto.Telefone;
        condominio.Email = dto.Email;
        condominio.Cep = dto.Cep;
        condominio.Logradouro = dto.Logradouro;
        condominio.Numero = dto.Numero;
        condominio.Complemento = dto.Complemento;
        condominio.Bairro = dto.Bairro;
        condominio.Cidade = dto.Cidade;
        condominio.Estado = dto.Estado;
        condominio.QuantidadeUnidades = dto.QuantidadeUnidades;
        condominio.TaxaCondominio = dto.TaxaCondominio;
        condominio.DiaVencimentoBoleto = dto.DiaVencimentoBoleto;
        condominio.UpdatedAt = DateTime.UtcNow;

        await _condominioRepository.UpdateAsync(condominio);
    }

    public async Task DeleteAsync(Guid id)
    {
        var condominio = await _condominioRepository.GetByIdAsync(id);
        if (condominio == null)
            throw new KeyNotFoundException("Condomínio não encontrado");

        await _condominioRepository.DeleteAsync(condominio);
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync(Guid condominioId)
    {
        // Implementar lógica de estatísticas
        return new DashboardStatsDto
        {
            TotalUnidades = 0,
            TotalMoradores = 0,
            ReceitaMensal = 0,
            DespesaMensal = 0,
            SaldoAtual = 0
        };
    }

    private static CondominioDto MapToDto(Condominio condominio)
    {
        return new CondominioDto
        {
            Id = condominio.Id,
            Nome = condominio.Nome,
            Cnpj = condominio.Cnpj,
            Telefone = condominio.Telefone,
            Email = condominio.Email,
            Endereco = $"{condominio.Logradouro}, {condominio.Numero} - {condominio.Cidade}/{condominio.Estado}",
            QuantidadeUnidades = condominio.QuantidadeUnidades,
            TaxaCondominio = condominio.TaxaCondominio,
            DiaVencimentoBoleto = condominio.DiaVencimentoBoleto,
            Plano = condominio.Plano,
            IsActive = condominio.IsActive
        };
    }
}

