using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MetodosPagoController(MetodosPagoService metodosPagoService) : ControllerBase
{
    // GET: api/MetodosPago
    [HttpGet]
    public async Task<ActionResult<List<MetodoPagoDto>>> Get()
    {
        var metodosPagoResult = await metodosPagoService.GetList(m => true);

        if (metodosPagoResult.IsFailure)
        {
            return BadRequest(metodosPagoResult.Error);
        }

        return Ok(metodosPagoResult.Value.Adapt<List<MetodoPagoDto>>());
    }

    // GET: api/MetodosPago/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MetodoPagoDto>> GetById(int id)
    {
        var metodoPagoResult = await metodosPagoService.Buscar(id);

        if (metodoPagoResult.IsFailure)
        {
            return BadRequest(metodoPagoResult.Error);
        }

        if (metodoPagoResult.Value == null)
        {
            return NotFound();
        }

        return Ok(metodoPagoResult.Value.Adapt<MetodoPagoDto>());
    }

    // POST: api/MetodosPago
    [HttpPost]
    public async Task<ActionResult<MetodoPagoDto>> Post([FromBody] MetodoPagoDto metodoPagoDto)
    {
        var metodoPago = metodoPagoDto.Adapt<MetodosPago>();

        if (metodoPago.MetodoPagoId != 0)
        {
            return BadRequest("Para crear un registro el MetodoPagoId debe ser 0.");
        }

        if (!TryValidateModel(metodoPago))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await metodosPagoService.Guardar(metodoPago);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(metodoPago.Adapt<MetodoPagoDto>());
    }

    // PUT: api/MetodosPago/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] MetodoPagoDto metodoPagoDto)
    {
        var metodoPago = metodoPagoDto.Adapt<MetodosPago>();

        if (!TryValidateModel(metodoPago))
        {
            return ValidationProblem(ModelState);
        }

        if (id != metodoPago.MetodoPagoId)
        {
            return BadRequest();
        }

        var metodoPagoActual = await metodosPagoService.Buscar(id);

        if (metodoPagoActual.IsFailure)
        {
            return BadRequest(metodoPagoActual.Error);
        }

        if (metodoPagoActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await metodosPagoService.Guardar(metodoPago);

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

    // DELETE: api/MetodosPago/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var metodoPago = await metodosPagoService.Buscar(id);

        if (metodoPago.IsFailure)
        {
            return BadRequest(metodoPago.Error);
        }

        if (metodoPago.Value == null)
        {
            return NotFound();
        }

        var resultado = await metodosPagoService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el método de pago porque tiene cobros asociados.");
        }

        return NoContent();
    }
}
