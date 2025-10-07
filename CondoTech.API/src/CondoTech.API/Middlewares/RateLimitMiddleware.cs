namespace CondoTech.API.Middlewares;

public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;

    public RateLimitMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Implementar lógica de rate limiting
        // Por exemplo, usando AspNetCoreRateLimit ou implementação customizada
        
        await _next(context);
    }
}

