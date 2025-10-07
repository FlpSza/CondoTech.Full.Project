using Microsoft.AspNetCore.Mvc.Filters;

namespace CondoTech.API.Filters;

public class AuthorizationFilter : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // Implementar lógica de autorização customizada se necessário
    }
}

