using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FinanceiroController : ControllerBase
{
    [HttpGet("lancamentos")]
    public IActionResult GetLancamentos()
    {
        return Ok(new { message = "Lista de lançamentos - implementar" });
    }

    [HttpGet("saldo")]
    public IActionResult GetSaldo()
    {
        return Ok(new { message = "Saldo atual - implementar" });
    }
}

