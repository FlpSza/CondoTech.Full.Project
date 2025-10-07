using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Repositories.Interfaces;

public interface IReservaRepository : IRepository<Reserva>
{
    Task<IEnumerable<Reserva>> GetByCondominioAsync(Guid condominioId);
    Task<IEnumerable<Reserva>> GetByAreaComumAsync(Guid areaComumId);
}

