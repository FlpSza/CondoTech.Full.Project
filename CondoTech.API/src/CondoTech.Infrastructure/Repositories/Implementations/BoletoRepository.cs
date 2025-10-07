using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;
using CondoTech.Infrastructure.Data.Context;
using CondoTech.Infrastructure.Repositories.Interfaces;

namespace CondoTech.Infrastructure.Repositories.Implementations;

public class BoletoRepository : Repository<Boleto>, IBoletoRepository
{
    public BoletoRepository(CondoTechDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Boleto>> GetByUnidadeAsync(Guid unidadeId)
    {
        return await _dbSet
            .Where(b => b.UnidadeId == unidadeId && b.IsActive)
            .OrderByDescending(b => b.DataVencimento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Boleto>> GetByCondominioAsync(Guid condominioId)
    {
        return await _dbSet
            .Where(b => b.CondominioId == condominioId && b.IsActive)
            .OrderByDescending(b => b.DataVencimento)
            .ToListAsync();
    }
}

