using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AgendasController(AgendasService agendasService) : ControllerBase
{
    // GET: api/Agendas
    [HttpGet]
    public async Task<ActionResult<List<AgendaDto>>> Get()
    {
        var agendasResult = await agendasService.GetList(a => true);

        if (agendasResult.IsFailure)
        {
            return BadRequest(agendasResult.Error);
        }

        return Ok(agendasResult.Value.Adapt<List<AgendaDto>>());
    }

    // GET: api/Agendas/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AgendaDto>> GetById(int id)
    {
        var agendaResult = await agendasService.Buscar(id);

        if (agendaResult.IsFailure)
        {
            return BadRequest(agendaResult.Error);
        }

        if (agendaResult.Value == null)
        {
            return NotFound();
        }

        return Ok(agendaResult.Value.Adapt<AgendaDto>());
    }

    // POST: api/Agendas
    [HttpPost]
    public async Task<ActionResult<AgendaDto>> Post([FromBody] AgendaDto agendaDto)
    {
        var agenda = agendaDto.Adapt<Agendas>();

        if (agenda.AgendaId != 0)
        {
            return BadRequest("Para crear un registro el AgendaId debe ser 0.");
        }

        if (!TryValidateModel(agenda))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await agendasService.Guardar(agenda);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(agenda.Adapt<AgendaDto>());
    }

    // PUT: api/Agendas/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] AgendaDto agendaDto)
    {
        var agenda = agendaDto.Adapt<Agendas>();

        if (!TryValidateModel(agenda))
        {
            return ValidationProblem(ModelState);
        }

        if (id != agenda.AgendaId)
        {
            return BadRequest();
        }

        var agendaActual = await agendasService.Buscar(id);

        if (agendaActual.IsFailure)
        {
            return BadRequest(agendaActual.Error);
        }

        if (agendaActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await agendasService.Guardar(agenda);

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

    // DELETE: api/Agendas/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var agenda = await agendasService.Buscar(id);

        if (agenda.IsFailure)
        {
            return BadRequest(agenda.Error);
        }

        if (agenda.Value == null)
        {
            return NotFound();
        }

        var resultado = await agendasService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar la visita porque la solicitud ya avanzó o el trabajo ya se realizó.");
        }

        return NoContent();
    }
}
