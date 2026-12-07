using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TiposComprobantesController(TiposComprobantesService tiposComprobantesService) : ControllerBase
{
    // GET: api/TiposComprobantes
    [HttpGet]
    public async Task<ActionResult<List<TipoComprobanteDto>>> Get()
    {
        var tiposComprobantesResult = await tiposComprobantesService.GetList(t => true);

        if (tiposComprobantesResult.IsFailure)
        {
            return BadRequest(tiposComprobantesResult.Error);
        }

        return Ok(tiposComprobantesResult.Value.Adapt<List<TipoComprobanteDto>>());
    }

    // GET: api/TiposComprobantes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TipoComprobanteDto>> GetById(int id)
    {
        var tipoComprobanteResult = await tiposComprobantesService.Buscar(id);

        if (tipoComprobanteResult.IsFailure)
        {
            return BadRequest(tipoComprobanteResult.Error);
        }

        if (tipoComprobanteResult.Value == null)
        {
            return NotFound();
        }

        return Ok(tipoComprobanteResult.Value.Adapt<TipoComprobanteDto>());
    }

    // POST: api/TiposComprobantes
    [HttpPost]
    public async Task<ActionResult<TipoComprobanteDto>> Post([FromBody] TipoComprobanteDto tipoComprobanteDto)
    {
        var tipoComprobante = tipoComprobanteDto.Adapt<TiposComprobantes>();

        if (tipoComprobante.TipoComprobanteId != 0)
        {
            return BadRequest("Para crear un registro el TipoComprobanteId debe ser 0.");
        }

        if (!TryValidateModel(tipoComprobante))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await tiposComprobantesService.Guardar(tipoComprobante);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(tipoComprobante.Adapt<TipoComprobanteDto>());
    }

    // PUT: api/TiposComprobantes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] TipoComprobanteDto tipoComprobanteDto)
    {
        var tipoComprobante = tipoComprobanteDto.Adapt<TiposComprobantes>();

        if (!TryValidateModel(tipoComprobante))
        {
            return ValidationProblem(ModelState);
        }

        if (id != tipoComprobante.TipoComprobanteId)
        {
            return BadRequest();
        }

        var tipoComprobanteActual = await tiposComprobantesService.Buscar(id);

        if (tipoComprobanteActual.IsFailure)
        {
            return BadRequest(tipoComprobanteActual.Error);
        }

        if (tipoComprobanteActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await tiposComprobantesService.Guardar(tipoComprobante);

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

    // DELETE: api/TiposComprobantes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tipoComprobante = await tiposComprobantesService.Buscar(id);

        if (tipoComprobante.IsFailure)
        {
            return BadRequest(tipoComprobante.Error);
        }

        if (tipoComprobante.Value == null)
        {
            return NotFound();
        }

        var resultado = await tiposComprobantesService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el tipo de comprobante porque tiene cobros asociados.");
        }

        return NoContent();
    }
}
