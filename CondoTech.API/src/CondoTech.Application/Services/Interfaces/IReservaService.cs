using CondoTech.Application.DTOs.Reserva;

namespace CondoTech.Application.Services.Interfaces;

public interface IReservaService
{
    Task<IEnumerable<ReservaDto>> GetByCondominioAsync(Guid condominioId);
    Task<ReservaDto?> GetByIdAsync(Guid id);
    Task<ReservaDto> CreateAsync(CreateReservaDto dto);
    Task AprovarAsync(Guid id);
    Task RejeitarAsync(Guid id);
    Task CancelarAsync(Guid id);
}

