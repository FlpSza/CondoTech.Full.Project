using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CondoTech.Application.Services.Interfaces;
using CondoTech.Application.DTOs.Condominio;

namespace CondoTech.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CondominiosController : ControllerBase
{
    private readonly ICondominioService _condominioService;
    private readonly ILogger<CondominiosController> _logger;

    public CondominiosController(
        ICondominioService condominioService,
        ILogger<CondominiosController> logger)
    {
        _condominioService = condominioService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var condominios = await _condominioService.GetAllAsync();
        return Ok(condominios);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var condominio = await _condominioService.GetByIdAsync(id);
        if (condominio == null)
            return NotFound();
        
        return Ok(condominio);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCondominioDto dto)
    {
        var condominio = await _condominioService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = condominio.Id }, condominio);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Sindico")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCondominioDto dto)
    {
        await _condominioService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _condominioService.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/dashboard")]
    public async Task<IActionResult> GetDashboard(Guid id)
    {
        var stats = await _condominioService.GetDashboardStatsAsync(id);
        return Ok(stats);
    }
}

