using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStats()
    {
        return Ok(new 
        { 
            message = "Dashboard stats - implementar",
            totalUnidades = 0,
            totalMoradores = 0,
            receita = 0,
            despesas = 0
        });
    }
}

