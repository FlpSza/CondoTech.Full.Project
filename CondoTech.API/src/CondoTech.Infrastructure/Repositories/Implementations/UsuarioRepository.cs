using Microsoft.EntityFrameworkCore;
using CondoTech.Domain.Entities;
using CondoTech.Infrastructure.Data.Context;
using CondoTech.Infrastructure.Repositories.Interfaces;

namespace CondoTech.Infrastructure.Repositories.Implementations;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(CondoTechDbContext context) : base(context)
    {
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
    }

    public async Task<IEnumerable<Usuario>> GetByCondominioAsync(Guid condominioId)
    {
        return await _dbSet
            .Where(u => u.CondominioId == condominioId && u.IsActive)
            .ToListAsync();
    }
}

