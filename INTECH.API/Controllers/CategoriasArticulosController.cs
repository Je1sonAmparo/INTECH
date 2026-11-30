using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasArticulosController(CategoriasArticulosService categoriasArticulosService) : ControllerBase
{
    // GET: api/CategoriasArticulos
    [HttpGet]
    public async Task<ActionResult<List<CategoriaArticuloDto>>> Get()
    {
        var categoriasArticulosResult = await categoriasArticulosService.GetList(c => true);

        if (categoriasArticulosResult.IsFailure)
        {
            return BadRequest(categoriasArticulosResult.Error);
        }

        return Ok(categoriasArticulosResult.Value.Adapt<List<CategoriaArticuloDto>>());
    }

    // GET: api/CategoriasArticulos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaArticuloDto>> GetById(int id)
    {
        var categoriaArticuloResult = await categoriasArticulosService.Buscar(id);

        if (categoriaArticuloResult.IsFailure)
        {
            return BadRequest(categoriaArticuloResult.Error);
        }

        if (categoriaArticuloResult.Value == null)
        {
            return NotFound();
        }

        return Ok(categoriaArticuloResult.Value.Adapt<CategoriaArticuloDto>());
    }

    // POST: api/CategoriasArticulos
    [HttpPost]
    public async Task<ActionResult<CategoriaArticuloDto>> Post([FromBody] CategoriaArticuloDto categoriaArticuloDto)
    {
        var categoriaArticulo = categoriaArticuloDto.Adapt<CategoriasArticulos>();

        if (!TryValidateModel(categoriaArticulo))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await categoriasArticulosService.Guardar(categoriaArticulo);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(categoriaArticulo.Adapt<CategoriaArticuloDto>());
    }

    // PUT: api/CategoriasArticulos/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CategoriaArticuloDto categoriaArticuloDto)
    {
        var categoriaArticulo = categoriaArticuloDto.Adapt<CategoriasArticulos>();

        if (!TryValidateModel(categoriaArticulo))
        {
            return ValidationProblem(ModelState);
        }

        if (id != categoriaArticulo.CategoriaArticuloId)
        {
            return BadRequest();
        }

        var categoriaArticuloActual = await categoriasArticulosService.Buscar(id);

        if (categoriaArticuloActual.IsFailure)
        {
            return BadRequest(categoriaArticuloActual.Error);
        }

        if (categoriaArticuloActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await categoriasArticulosService.Guardar(categoriaArticulo);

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

    // DELETE: api/CategoriasArticulos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoriaArticulo = await categoriasArticulosService.Buscar(id);

        if (categoriaArticulo.IsFailure)
        {
            return BadRequest(categoriaArticulo.Error);
        }

        if (categoriaArticulo.Value == null)
        {
            return NotFound();
        }

        var resultado = await categoriasArticulosService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar la categoría porque tiene artículos asociados.");
        }

        return NoContent();
    }
}
