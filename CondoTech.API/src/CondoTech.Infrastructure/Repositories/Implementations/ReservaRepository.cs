using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;
using CondoTech.Infrastructure.Data.Context;
using CondoTech.Infrastructure.Repositories.Interfaces;

namespace CondoTech.Infrastructure.Repositories.Implementations;

public class ReservaRepository : Repository<Reserva>, IReservaRepository
{
    public ReservaRepository(CondoTechDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Reserva>> GetByCondominioAsync(Guid condominioId)
    {
        return await _dbSet
            .Include(r => r.AreaComum)
            .Include(r => r.Unidade)
            .Where(r => r.AreaComum!.CondominioId == condominioId && r.IsActive)
            .OrderByDescending(r => r.DataInicio)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reserva>> GetByAreaComumAsync(Guid areaComumId)
    {
        return await _dbSet
            .Where(r => r.AreaComumId == areaComumId && r.IsActive)
            .OrderBy(r => r.DataInicio)
            .ToListAsync();
    }
}

