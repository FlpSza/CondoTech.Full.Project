using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Repositories.Interfaces;

public interface IBoletoRepository : IRepository<Boleto>
{
    Task<IEnumerable<Boleto>> GetByUnidadeAsync(Guid unidadeId);
    Task<IEnumerable<Boleto>> GetByCondominioAsync(Guid condominioId);
}

