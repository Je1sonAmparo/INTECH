using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LevantamientosController(LevantamientosService levantamientosService) : ControllerBase
{
    // GET: api/Levantamientos
    [HttpGet]
    public async Task<ActionResult<List<LevantamientoDto>>> Get()
    {
        var levantamientosResult = await levantamientosService.GetList(l => true);

        if (levantamientosResult.IsFailure)
        {
            return BadRequest(levantamientosResult.Error);
        }

        return Ok(levantamientosResult.Value.Adapt<List<LevantamientoDto>>());
    }

    // GET: api/Levantamientos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LevantamientoDto>> GetById(int id)
    {
        var levantamientoResult = await levantamientosService.Buscar(id);

        if (levantamientoResult.IsFailure)
        {
            return BadRequest(levantamientoResult.Error);
        }

        if (levantamientoResult.Value == null)
        {
            return NotFound();
        }

        return Ok(levantamientoResult.Value.Adapt<LevantamientoDto>());
    }

    // POST: api/Levantamientos
    [HttpPost]
    public async Task<ActionResult<LevantamientoDto>> Post([FromBody] LevantamientoDto levantamientoDto)
    {
        var levantamiento = levantamientoDto.Adapt<Levantamientos>();

        if (levantamiento.LevantamientoId != 0)
        {
            return BadRequest("Para crear un registro el LevantamientoId debe ser 0.");
        }

        if (!TryValidateModel(levantamiento))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await levantamientosService.Guardar(levantamiento);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(levantamiento.Adapt<LevantamientoDto>());
    }

    // PUT: api/Levantamientos/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] LevantamientoDto levantamientoDto)
    {
        var levantamiento = levantamientoDto.Adapt<Levantamientos>();

        if (!TryValidateModel(levantamiento))
        {
            return ValidationProblem(ModelState);
        }

        if (id != levantamiento.LevantamientoId)
        {
            return BadRequest();
        }

        var levantamientoActual = await levantamientosService.Buscar(id);

        if (levantamientoActual.IsFailure)
        {
            return BadRequest(levantamientoActual.Error);
        }

        if (levantamientoActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await levantamientosService.Guardar(levantamiento);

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

    // DELETE: api/Levantamientos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var levantamiento = await levantamientosService.Buscar(id);

        if (levantamiento.IsFailure)
        {
            return BadRequest(levantamiento.Error);
        }

        if (levantamiento.Value == null)
        {
            return NotFound();
        }

        var resultado = await levantamientosService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el levantamiento porque es un borrador, tiene detalles o la solicitud ya avanzó.");
        }

        return NoContent();
    }
}
