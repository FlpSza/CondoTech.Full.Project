using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservasController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(new { message = "Lista de reservas - implementar" });
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok(new { message = "Criar reserva - implementar" });
    }
}

