using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssembleiasController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(new { message = "Lista de assembleias - implementar" });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Sindico")]
    public IActionResult Create()
    {
        return Ok(new { message = "Criar assembleia - implementar" });
    }
}

