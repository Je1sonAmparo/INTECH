using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EntradasController(EntradasService entradasService) : ControllerBase
{
    // GET: api/Entradas
    [HttpGet]
    public async Task<ActionResult<List<EntradaDto>>> Get()
    {
        var entradasResult = await entradasService.GetList(e => true);

        if (entradasResult.IsFailure)
        {
            return BadRequest(entradasResult.Error);
        }

        return Ok(entradasResult.Value.Adapt<List<EntradaDto>>());
    }

    // GET: api/Entradas/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EntradaDto>> GetById(int id)
    {
        var entradaResult = await entradasService.Buscar(id);

        if (entradaResult.IsFailure)
        {
            return BadRequest(entradaResult.Error);
        }

        if (entradaResult.Value == null)
        {
            return NotFound();
        }

        return Ok(entradaResult.Value.Adapt<EntradaDto>());
    }

    // POST: api/Entradas
    [HttpPost]
    public async Task<ActionResult<EntradaDto>> Post([FromBody] EntradaDto entradaDto)
    {
        var entrada = entradaDto.Adapt<Entradas>();

        if (entrada.EntradaId != 0)
        {
            return BadRequest("Para crear un registro el EntradaId debe ser 0.");
        }

        if (!TryValidateModel(entrada))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await entradasService.Guardar(entrada);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(entrada.Adapt<EntradaDto>());
    }

    // PUT: api/Entradas/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] EntradaDto entradaDto)
    {
        var entrada = entradaDto.Adapt<Entradas>();

        if (!TryValidateModel(entrada))
        {
            return ValidationProblem(ModelState);
        }

        if (id != entrada.EntradaId)
        {
            return BadRequest();
        }

        var entradaActual = await entradasService.Buscar(id);

        if (entradaActual.IsFailure)
        {
            return BadRequest(entradaActual.Error);
        }

        if (entradaActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await entradasService.Guardar(entrada);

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

    // DELETE: api/Entradas/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entrada = await entradasService.Buscar(id);

        if (entrada.IsFailure)
        {
            return BadRequest(entrada.Error);
        }

        if (entrada.Value == null)
        {
            return NotFound();
        }

        var resultado = await entradasService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se pudo eliminar la entrada.");
        }

        return NoContent();
    }
}
