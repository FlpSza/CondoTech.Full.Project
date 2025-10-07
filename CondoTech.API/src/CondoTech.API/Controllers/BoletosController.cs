using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BoletosController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(new { message = "Lista de boletos - implementar" });
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        return Ok(new { message = $"Boleto {id} - implementar" });
    }

    [HttpPost("gerar")]
    public IActionResult GerarBoletos()
    {
        return Ok(new { message = "Gerar boletos - implementar" });
    }
}

