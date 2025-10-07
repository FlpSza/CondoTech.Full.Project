using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;
using CondoTech.Infrastructure.Data.Context;
using CondoTech.Infrastructure.Repositories.Interfaces;

namespace CondoTech.Infrastructure.Repositories.Implementations;

public class UnidadeRepository : Repository<Unidade>, IUnidadeRepository
{
    public UnidadeRepository(CondoTechDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Unidade>> GetByCondominioAsync(Guid condominioId)
    {
        return await _dbSet
            .Where(u => u.CondominioId == condominioId && u.IsActive)
            .ToListAsync();
    }
}

