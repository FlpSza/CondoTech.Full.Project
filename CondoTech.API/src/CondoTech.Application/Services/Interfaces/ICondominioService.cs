using CondoTech.Application.DTOs.Condominio;
using CondoTech.Application.DTOs.Dashboard;

namespace CondoTech.Application.Services.Interfaces;

public interface ICondominioService
{
    Task<IEnumerable<CondominioDto>> GetAllAsync();
    Task<CondominioDto?> GetByIdAsync(Guid id);
    Task<CondominioDto> CreateAsync(CreateCondominioDto dto);
    Task UpdateAsync(Guid id, UpdateCondominioDto dto);
    Task DeleteAsync(Guid id);
    Task<DashboardStatsDto> GetDashboardStatsAsync(Guid condominioId);
}

