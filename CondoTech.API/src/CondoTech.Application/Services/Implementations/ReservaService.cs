using CondoTech.Application.DTOs.Reserva;
using CondoTech.Application.Services.Interfaces;

namespace CondoTech.Application.Services.Implementations;

public class ReservaService : IReservaService
{
    public Task<IEnumerable<ReservaDto>> GetByCondominioAsync(Guid condominioId)
    {
        throw new NotImplementedException();
    }

    public Task<ReservaDto?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<ReservaDto> CreateAsync(CreateReservaDto dto)
    {
        throw new NotImplementedException();
    }

    public Task AprovarAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task RejeitarAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task CancelarAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}

