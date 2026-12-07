using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdenesTrabajoController(OrdenesTrabajoService ordenesTrabajoService) : ControllerBase
{
    // GET: api/OrdenesTrabajo
    [HttpGet]
    public async Task<ActionResult<List<OrdenTrabajoDto>>> Get()
    {
        var ordenesTrabajoResult = await ordenesTrabajoService.GetList(o => true);

        if (ordenesTrabajoResult.IsFailure)
        {
            return BadRequest(ordenesTrabajoResult.Error);
        }

        return Ok(ordenesTrabajoResult.Value.Adapt<List<OrdenTrabajoDto>>());
    }

    // GET: api/OrdenesTrabajo/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrdenTrabajoDto>> GetById(int id)
    {
        var ordenTrabajoResult = await ordenesTrabajoService.Buscar(id);

        if (ordenTrabajoResult.IsFailure)
        {
            return BadRequest(ordenTrabajoResult.Error);
        }

        if (ordenTrabajoResult.Value == null)
        {
            return NotFound();
        }

        return Ok(ordenTrabajoResult.Value.Adapt<OrdenTrabajoDto>());
    }

    // POST: api/OrdenesTrabajo
    [HttpPost]
    public async Task<ActionResult<OrdenTrabajoDto>> Post([FromBody] OrdenTrabajoDto ordenTrabajoDto)
    {
        var ordenTrabajo = ordenTrabajoDto.Adapt<OrdenesTrabajo>();

        if (ordenTrabajo.OrdenTrabajoId != 0)
        {
            return BadRequest("Para crear un registro el OrdenTrabajoId debe ser 0.");
        }

        if (!TryValidateModel(ordenTrabajo))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await ordenesTrabajoService.Guardar(ordenTrabajo);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(ordenTrabajo.Adapt<OrdenTrabajoDto>());
    }

    // PUT: api/OrdenesTrabajo/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] OrdenTrabajoDto ordenTrabajoDto)
    {
        var ordenTrabajo = ordenTrabajoDto.Adapt<OrdenesTrabajo>();

        if (!TryValidateModel(ordenTrabajo))
        {
            return ValidationProblem(ModelState);
        }

        if (id != ordenTrabajo.OrdenTrabajoId)
        {
            return BadRequest();
        }

        var ordenTrabajoActual = await ordenesTrabajoService.Buscar(id);

        if (ordenTrabajoActual.IsFailure)
        {
            return BadRequest(ordenTrabajoActual.Error);
        }

        if (ordenTrabajoActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await ordenesTrabajoService.Guardar(ordenTrabajo);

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

    // DELETE: api/OrdenesTrabajo/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ordenTrabajo = await ordenesTrabajoService.Buscar(id);

        if (ordenTrabajo.IsFailure)
        {
            return BadRequest(ordenTrabajo.Error);
        }

        if (ordenTrabajo.Value == null)
        {
            return NotFound();
        }

        var resultado = await ordenesTrabajoService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar la orden de trabajo porque ya fue realizada.");
        }

        return NoContent();
    }
}
