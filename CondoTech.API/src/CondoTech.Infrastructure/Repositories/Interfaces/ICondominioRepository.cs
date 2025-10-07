using CondoTech.Domain.Entities;

namespace CondoTech.Infrastructure.Repositories.Interfaces;

public interface ICondominioRepository : IRepository<Condominio>
{
    Task<Condominio?> GetByCnpjAsync(string cnpj);
}

