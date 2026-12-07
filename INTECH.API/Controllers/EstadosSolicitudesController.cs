using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EstadosSolicitudesController(EstadosSolicitudesService estadosSolicitudesService) : ControllerBase
{
    // GET: api/EstadosSolicitudes
    [HttpGet]
    public async Task<ActionResult<List<EstadoSolicitudDto>>> Get()
    {
        var estadosSolicitudesResult = await estadosSolicitudesService.GetList(e => true);

        if (estadosSolicitudesResult.IsFailure)
        {
            return BadRequest(estadosSolicitudesResult.Error);
        }

        return Ok(estadosSolicitudesResult.Value.Adapt<List<EstadoSolicitudDto>>());
    }

    // GET: api/EstadosSolicitudes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EstadoSolicitudDto>> GetById(int id)
    {
        var estadoSolicitudResult = await estadosSolicitudesService.Buscar(id);

        if (estadoSolicitudResult.IsFailure)
        {
            return BadRequest(estadoSolicitudResult.Error);
        }

        if (estadoSolicitudResult.Value == null)
        {
            return NotFound();
        }

        return Ok(estadoSolicitudResult.Value.Adapt<EstadoSolicitudDto>());
    }

    // POST: api/EstadosSolicitudes
    [HttpPost]
    public async Task<ActionResult<EstadoSolicitudDto>> Post([FromBody] EstadoSolicitudDto estadoSolicitudDto)
    {
        var estadoSolicitud = estadoSolicitudDto.Adapt<EstadosSolicitudes>();

        if (estadoSolicitud.EstadoSolicitudId != 0)
        {
            return BadRequest("Para crear un registro el EstadoSolicitudId debe ser 0.");
        }

        if (!TryValidateModel(estadoSolicitud))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await estadosSolicitudesService.Guardar(estadoSolicitud);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(estadoSolicitud.Adapt<EstadoSolicitudDto>());
    }

    // PUT: api/EstadosSolicitudes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] EstadoSolicitudDto estadoSolicitudDto)
    {
        var estadoSolicitud = estadoSolicitudDto.Adapt<EstadosSolicitudes>();

        if (!TryValidateModel(estadoSolicitud))
        {
            return ValidationProblem(ModelState);
        }

        if (id != estadoSolicitud.EstadoSolicitudId)
        {
            return BadRequest();
        }

        var estadoSolicitudActual = await estadosSolicitudesService.Buscar(id);

        if (estadoSolicitudActual.IsFailure)
        {
            return BadRequest(estadoSolicitudActual.Error);
        }

        if (estadoSolicitudActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await estadosSolicitudesService.Guardar(estadoSolicitud);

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

    // DELETE: api/EstadosSolicitudes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var estadoSolicitud = await estadosSolicitudesService.Buscar(id);

        if (estadoSolicitud.IsFailure)
        {
            return BadRequest(estadoSolicitud.Error);
        }

        if (estadoSolicitud.Value == null)
        {
            return NotFound();
        }

        var resultado = await estadosSolicitudesService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el estado porque tiene solicitudes asociadas.");
        }

        return NoContent();
    }
}
