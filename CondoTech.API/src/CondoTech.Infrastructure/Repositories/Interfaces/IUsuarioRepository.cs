using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Repositories.Interfaces;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<IEnumerable<Usuario>> GetByCondominioAsync(Guid condominioId);
}

