using Examen.Application.DTOs;
using Examen.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExamenController : ControllerBase
{
    private readonly IExamenService _service;

    public ExamenController(IExamenService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ConsultarExamen()
    {
        var result = await _service.ConsultarExamen();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AgregarExamen([FromBody] ExamenDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "El nombre es obligatorio." });

        var result = await _service.AgregarExamen(dto);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> ActualizarExamen([FromBody] ExamenDto dto)
    {
        if (dto.IdExamen <= 0)
            return BadRequest(new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "El ID del examen es inválido." });

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest(new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "El nombre es obligatorio." });

        var result = await _service.ActualizarExamen(dto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarExamen(int id)
    {
        if (id <= 0)
            return BadRequest(new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "El ID del examen es inválido." });

        var result = await _service.EliminarExamen(id);
        return Ok(result);
    }
}
