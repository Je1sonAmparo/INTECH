using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HistorialesController(HistorialesService historialesService) : ControllerBase
{
    // GET: api/Historiales
    [HttpGet]
    public async Task<ActionResult<List<HistorialDto>>> Get()
    {
        var historialesResult = await historialesService.GetList(h => true);

        if (historialesResult.IsFailure)
        {
            return BadRequest(historialesResult.Error);
        }

        return Ok(historialesResult.Value.Adapt<List<HistorialDto>>());
    }

    // GET: api/Historiales/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<HistorialDto>> GetById(int id)
    {
        var historialResult = await historialesService.Buscar(id);

        if (historialResult.IsFailure)
        {
            return BadRequest(historialResult.Error);
        }

        if (historialResult.Value == null)
        {
            return NotFound();
        }

        return Ok(historialResult.Value.Adapt<HistorialDto>());
    }

    // POST: api/Historiales
    [HttpPost]
    public async Task<ActionResult<HistorialDto>> Post([FromBody] HistorialDto historialDto)
    {
        var historial = historialDto.Adapt<Historiales>();

        if (historial.HistorialId != 0)
        {
            return BadRequest("Para crear un registro el HistorialId debe ser 0.");
        }

        if (!TryValidateModel(historial))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await historialesService.Guardar(historial);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(historial.Adapt<HistorialDto>());
    }

    // PUT: api/Historiales/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] HistorialDto historialDto)
    {
        var historial = historialDto.Adapt<Historiales>();

        if (!TryValidateModel(historial))
        {
            return ValidationProblem(ModelState);
        }

        if (id != historial.HistorialId)
        {
            return BadRequest();
        }

        var historialActual = await historialesService.Buscar(id);

        if (historialActual.IsFailure)
        {
            return BadRequest(historialActual.Error);
        }

        if (historialActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await historialesService.Guardar(historial);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return NoContent();
    }

    // DELETE: api/Historiales/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var historial = await historialesService.Buscar(id);

        if (historial.IsFailure)
        {
            return BadRequest(historial.Error);
        }

        if (historial.Value == null)
        {
            return NotFound();
        }

        var resultado = await historialesService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se pudo eliminar el historial.");
        }

        return NoContent();
    }
}
