using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;
using CondoTech.Infrastructure.Data.Context;
using CondoTech.Infrastructure.Repositories.Interfaces;

namespace CondoTech.Infrastructure.Repositories.Implementations;

public class CondominioRepository : Repository<Condominio>, ICondominioRepository
{
    public CondominioRepository(CondoTechDbContext context) : base(context)
    {
    }

    public async Task<Condominio?> GetByCnpjAsync(string cnpj)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Cnpj == cnpj);
    }
}

