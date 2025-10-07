using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Repositories.Interfaces;

public interface IUnidadeRepository : IRepository<Unidade>
{
    Task<IEnumerable<Unidade>> GetByCondominioAsync(Guid condominioId);
}

