using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProveedoresController(ProveedoresService proveedoresService) : ControllerBase
{
    // GET: api/Proveedores
    [HttpGet]
    public async Task<ActionResult<List<ProveedorDto>>> Get()
    {
        var proveedoresResult = await proveedoresService.GetList(p => true);

        if (proveedoresResult.IsFailure)
        {
            return BadRequest(proveedoresResult.Error);
        }

        return Ok(proveedoresResult.Value.Adapt<List<ProveedorDto>>());
    }

    // GET: api/Proveedores/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProveedorDto>> GetById(int id)
    {
        var proveedorResult = await proveedoresService.Buscar(id);

        if (proveedorResult.IsFailure)
        {
            return BadRequest(proveedorResult.Error);
        }

        if (proveedorResult.Value == null)
        {
            return NotFound();
        }

        return Ok(proveedorResult.Value.Adapt<ProveedorDto>());
    }

    // POST: api/Proveedores
    [HttpPost]
    public async Task<ActionResult<ProveedorDto>> Post([FromBody] ProveedorDto proveedorDto)
    {
        var proveedor = proveedorDto.Adapt<Proveedores>();

        if (proveedor.ProveedorId != 0)
        {
            return BadRequest("Para crear un registro el ProveedorId debe ser 0.");
        }

        if (!TryValidateModel(proveedor))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await proveedoresService.Guardar(proveedor);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(proveedor.Adapt<ProveedorDto>());
    }

    // PUT: api/Proveedores/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] ProveedorDto proveedorDto)
    {
        var proveedor = proveedorDto.Adapt<Proveedores>();

        if (!TryValidateModel(proveedor))
        {
            return ValidationProblem(ModelState);
        }

        if (id != proveedor.ProveedorId)
        {
            return BadRequest();
        }

        var proveedorActual = await proveedoresService.Buscar(id);

        if (proveedorActual.IsFailure)
        {
            return BadRequest(proveedorActual.Error);
        }

        if (proveedorActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await proveedoresService.Guardar(proveedor);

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

    // DELETE: api/Proveedores/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var proveedor = await proveedoresService.Buscar(id);

        if (proveedor.IsFailure)
        {
            return BadRequest(proveedor.Error);
        }

        if (proveedor.Value == null)
        {
            return NotFound();
        }

        var resultado = await proveedoresService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el proveedor porque tiene entradas asociadas.");
        }

        return NoContent();
    }
}
