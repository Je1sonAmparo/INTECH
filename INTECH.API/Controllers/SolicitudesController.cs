using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SolicitudesController(SolicitudesService solicitudesService) : ControllerBase
{
    // GET: api/Solicitudes
    [HttpGet]
    public async Task<ActionResult<List<SolicitudDto>>> Get()
    {
        var solicitudesResult = await solicitudesService.GetList(s => true);

        if (solicitudesResult.IsFailure)
        {
            return BadRequest(solicitudesResult.Error);
        }

        return Ok(solicitudesResult.Value.Adapt<List<SolicitudDto>>());
    }

    // GET: api/Solicitudes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SolicitudDto>> GetById(int id)
    {
        var solicitudResult = await solicitudesService.Buscar(id);

        if (solicitudResult.IsFailure)
        {
            return BadRequest(solicitudResult.Error);
        }

        if (solicitudResult.Value == null)
        {
            return NotFound();
        }

        return Ok(solicitudResult.Value.Adapt<SolicitudDto>());
    }

    // POST: api/Solicitudes
    [HttpPost]
    public async Task<ActionResult<SolicitudDto>> Post([FromBody] SolicitudDto solicitudDto)
    {
        var solicitud = solicitudDto.Adapt<Solicitudes>();

        if (solicitud.SolicitudId != 0)
        {
            return BadRequest("Para crear un registro el SolicitudId debe ser 0.");
        }

        if (!TryValidateModel(solicitud))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await solicitudesService.Guardar(solicitud);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(solicitud.Adapt<SolicitudDto>());
    }

    // PUT: api/Solicitudes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] SolicitudDto solicitudDto)
    {
        var solicitud = solicitudDto.Adapt<Solicitudes>();

        if (!TryValidateModel(solicitud))
        {
            return ValidationProblem(ModelState);
        }

        if (id != solicitud.SolicitudId)
        {
            return BadRequest();
        }

        var solicitudActual = await solicitudesService.Buscar(id);

        if (solicitudActual.IsFailure)
        {
            return BadRequest(solicitudActual.Error);
        }

        if (solicitudActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await solicitudesService.Guardar(solicitud);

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

    // DELETE: api/Solicitudes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var solicitud = await solicitudesService.Buscar(id);

        if (solicitud.IsFailure)
        {
            return BadRequest(solicitud.Error);
        }

        if (solicitud.Value == null)
        {
            return NotFound();
        }

        var resultado = await solicitudesService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar la solicitud por su estado actual.");
        }

        return NoContent();
    }
}
