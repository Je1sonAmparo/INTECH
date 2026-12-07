using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CotizacionesController(CotizacionesService cotizacionesService) : ControllerBase
{
    // GET: api/Cotizaciones
    [HttpGet]
    public async Task<ActionResult<List<CotizacionDto>>> Get()
    {
        var cotizacionesResult = await cotizacionesService.GetList(c => true);

        if (cotizacionesResult.IsFailure)
        {
            return BadRequest(cotizacionesResult.Error);
        }

        return Ok(cotizacionesResult.Value.Adapt<List<CotizacionDto>>());
    }

    // GET: api/Cotizaciones/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CotizacionDto>> GetById(int id)
    {
        var cotizacionResult = await cotizacionesService.Buscar(id);

        if (cotizacionResult.IsFailure)
        {
            return BadRequest(cotizacionResult.Error);
        }

        if (cotizacionResult.Value == null)
        {
            return NotFound();
        }

        return Ok(cotizacionResult.Value.Adapt<CotizacionDto>());
    }

    // POST: api/Cotizaciones
    [HttpPost]
    public async Task<ActionResult<CotizacionDto>> Post([FromBody] CotizacionDto cotizacionDto)
    {
        var cotizacion = cotizacionDto.Adapt<Cotizaciones>();

        if (cotizacion.CotizacionId != 0)
        {
            return BadRequest("Para crear un registro el CotizacionId debe ser 0.");
        }

        if (!TryValidateModel(cotizacion))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await cotizacionesService.Guardar(cotizacion);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(cotizacion.Adapt<CotizacionDto>());
    }

    // PUT: api/Cotizaciones/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CotizacionDto cotizacionDto)
    {
        var cotizacion = cotizacionDto.Adapt<Cotizaciones>();

        if (!TryValidateModel(cotizacion))
        {
            return ValidationProblem(ModelState);
        }

        if (id != cotizacion.CotizacionId)
        {
            return BadRequest();
        }

        var cotizacionActual = await cotizacionesService.Buscar(id);

        if (cotizacionActual.IsFailure)
        {
            return BadRequest(cotizacionActual.Error);
        }

        if (cotizacionActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await cotizacionesService.Guardar(cotizacion);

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

    // DELETE: api/Cotizaciones/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cotizacion = await cotizacionesService.Buscar(id);

        if (cotizacion.IsFailure)
        {
            return BadRequest(cotizacion.Error);
        }

        if (cotizacion.Value == null)
        {
            return NotFound();
        }

        var resultado = await cotizacionesService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar la cotización porque tiene una orden de trabajo o un cobro.");
        }

        return NoContent();
    }
}
