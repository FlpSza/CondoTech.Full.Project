using CondoTech.Application.DTOs.Financeiro;
using CondoTech.Application.Services.Interfaces;

namespace CondoTech.Application.Services.Implementations;

public class FinanceiroService : IFinanceiroService
{
    public Task<IEnumerable<LancamentoDto>> GetLancamentosAsync(Guid condominioId, DateTime? dataInicio, DateTime? dataFim)
    {
        throw new NotImplementedException();
    }

    public Task<LancamentoDto> CreateLancamentoAsync(CreateLancamentoDto dto)
    {
        throw new NotImplementedException();
    }

    public Task DeleteLancamentoAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetSaldoAtualAsync(Guid condominioId)
    {
        throw new NotImplementedException();
    }
}

