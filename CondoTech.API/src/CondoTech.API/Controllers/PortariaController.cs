using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PortariaController : ControllerBase
{
    [HttpGet("visitantes")]
    public IActionResult GetVisitantes()
    {
        return Ok(new { message = "Lista de visitantes - implementar" });
    }

    [HttpPost("registrar-entrada")]
    public IActionResult RegistrarEntrada()
    {
        return Ok(new { message = "Registrar entrada - implementar" });
    }
}

