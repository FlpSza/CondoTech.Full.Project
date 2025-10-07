using CondoTech.Application.DTOs.Financeiro;
using CondoTech.Application.Services.Interfaces;

namespace CondoTech.Application.Services.Implementations;

public class BoletoService : IBoletoService
{
    public Task<IEnumerable<BoletoDto>> GetByCondominioAsync(Guid condominioId, string? mesReferencia)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<BoletoDto>> GetByUnidadeAsync(Guid unidadeId)
    {
        throw new NotImplementedException();
    }

    public Task<BoletoDto?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task GerarBoletosAsync(CobrancaDto dto)
    {
        throw new NotImplementedException();
    }

    public Task RegistrarPagamentoAsync(Guid boletoId, DateTime dataPagamento)
    {
        throw new NotImplementedException();
    }

    public Task CancelarBoletoAsync(Guid boletoId)
    {
        throw new NotImplementedException();
    }
}

