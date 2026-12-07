using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ServiciosController(ServiciosService serviciosService) : ControllerBase
{
    // GET: api/Servicios
    [HttpGet]
    public async Task<ActionResult<List<ServicioDto>>> Get()
    {
        var serviciosResult = await serviciosService.GetList(s => true);

        if (serviciosResult.IsFailure)
        {
            return BadRequest(serviciosResult.Error);
        }

        return Ok(serviciosResult.Value.Adapt<List<ServicioDto>>());
    }

    // GET: api/Servicios/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServicioDto>> GetById(int id)
    {
        var servicioResult = await serviciosService.Buscar(id);

        if (servicioResult.IsFailure)
        {
            return BadRequest(servicioResult.Error);
        }

        if (servicioResult.Value == null)
        {
            return NotFound();
        }

        return Ok(servicioResult.Value.Adapt<ServicioDto>());
    }

    // POST: api/Servicios
    [HttpPost]
    public async Task<ActionResult<ServicioDto>> Post([FromBody] ServicioDto servicioDto)
    {
        var servicio = servicioDto.Adapt<Servicios>();

        if (servicio.ServicioId != 0)
        {
            return BadRequest("Para crear un registro el ServicioId debe ser 0.");
        }

        if (!TryValidateModel(servicio))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await serviciosService.Guardar(servicio);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(servicio.Adapt<ServicioDto>());
    }

    // PUT: api/Servicios/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] ServicioDto servicioDto)
    {
        var servicio = servicioDto.Adapt<Servicios>();

        if (!TryValidateModel(servicio))
        {
            return ValidationProblem(ModelState);
        }

        if (id != servicio.ServicioId)
        {
            return BadRequest();
        }

        var servicioActual = await serviciosService.Buscar(id);

        if (servicioActual.IsFailure)
        {
            return BadRequest(servicioActual.Error);
        }

        if (servicioActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await serviciosService.Guardar(servicio);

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

    // DELETE: api/Servicios/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var servicio = await serviciosService.Buscar(id);

        if (servicio.IsFailure)
        {
            return BadRequest(servicio.Error);
        }

        if (servicio.Value == null)
        {
            return NotFound();
        }

        var resultado = await serviciosService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se pudo eliminar el servicio.");
        }

        return NoContent();
    }
}
