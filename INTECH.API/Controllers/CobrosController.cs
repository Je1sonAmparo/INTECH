using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CobrosController(CobrosService cobrosService) : ControllerBase
{
    // GET: api/Cobros
    [HttpGet]
    public async Task<ActionResult<List<CobroDto>>> Get()
    {
        var cobrosResult = await cobrosService.GetList(c => true);

        if (cobrosResult.IsFailure)
        {
            return BadRequest(cobrosResult.Error);
        }

        return Ok(cobrosResult.Value.Adapt<List<CobroDto>>());
    }

    // GET: api/Cobros/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CobroDto>> GetById(int id)
    {
        var cobroResult = await cobrosService.Buscar(id);

        if (cobroResult.IsFailure)
        {
            return BadRequest(cobroResult.Error);
        }

        if (cobroResult.Value == null)
        {
            return NotFound();
        }

        return Ok(cobroResult.Value.Adapt<CobroDto>());
    }

    // POST: api/Cobros
    [HttpPost]
    public async Task<ActionResult<CobroDto>> Post([FromBody] CobroDto cobroDto)
    {
        var cobro = cobroDto.Adapt<Cobros>();

        if (cobro.CobroId != 0)
        {
            return BadRequest("Para crear un registro el CobroId debe ser 0.");
        }

        if (!TryValidateModel(cobro))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await cobrosService.Guardar(cobro);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(cobro.Adapt<CobroDto>());
    }

    // PUT: api/Cobros/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CobroDto cobroDto)
    {
        var cobro = cobroDto.Adapt<Cobros>();

        if (!TryValidateModel(cobro))
        {
            return ValidationProblem(ModelState);
        }

        if (id != cobro.CobroId)
        {
            return BadRequest();
        }

        var cobroActual = await cobrosService.Buscar(id);

        if (cobroActual.IsFailure)
        {
            return BadRequest(cobroActual.Error);
        }

        if (cobroActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await cobrosService.Guardar(cobro);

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

    // DELETE: api/Cobros/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cobro = await cobrosService.Buscar(id);

        if (cobro.IsFailure)
        {
            return BadRequest(cobro.Error);
        }

        if (cobro.Value == null)
        {
            return NotFound();
        }

        var resultado = await cobrosService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el cobro porque ya fue finalizado.");
        }

        return NoContent();
    }
}
