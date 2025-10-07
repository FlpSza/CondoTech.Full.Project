using CondoTech.Application.DTOs.Financeiro;

namespace CondoTech.Application.Services.Interfaces;

public interface IFinanceiroService
{
    Task<IEnumerable<LancamentoDto>> GetLancamentosAsync(Guid condominioId, DateTime? dataInicio, DateTime? dataFim);
    Task<LancamentoDto> CreateLancamentoAsync(CreateLancamentoDto dto);
    Task DeleteLancamentoAsync(Guid id);
    Task<decimal> GetSaldoAtualAsync(Guid condominioId);
}

