using CondoTech.Application.DTOs.Financeiro;

namespace CondoTech.Application.Services.Interfaces;

public interface IBoletoService
{
    Task<IEnumerable<BoletoDto>> GetByCondominioAsync(Guid condominioId, string? mesReferencia);
    Task<IEnumerable<BoletoDto>> GetByUnidadeAsync(Guid unidadeId);
    Task<BoletoDto?> GetByIdAsync(Guid id);
    Task GerarBoletosAsync(CobrancaDto dto);
    Task RegistrarPagamentoAsync(Guid boletoId, DateTime dataPagamento);
    Task CancelarBoletoAsync(Guid boletoId);
}

