namespace CondoTech.API.Middlewares;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Extrair tenant ID do header ou token
        var tenantId = context.Request.Headers["X-Tenant-ID"].FirstOrDefault();
        
        if (!string.IsNullOrEmpty(tenantId))
        {
            // Armazenar o tenant ID no contexto para uso posterior
            context.Items["TenantId"] = tenantId;
        }

        await _next(context);
    }
}

