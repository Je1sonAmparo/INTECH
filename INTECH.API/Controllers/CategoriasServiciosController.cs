using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasServiciosController(CategoriasServiciosService categoriasServiciosService) : ControllerBase
{
    // GET: api/CategoriasServicios
    [HttpGet]
    public async Task<ActionResult<List<CategoriaServicioDto>>> Get()
    {
        var categoriasServiciosResult = await categoriasServiciosService.GetList(c => true);

        if (categoriasServiciosResult.IsFailure)
        {
            return BadRequest(categoriasServiciosResult.Error);
        }

        return Ok(categoriasServiciosResult.Value.Adapt<List<CategoriaServicioDto>>());
    }

    // GET: api/CategoriasServicios/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaServicioDto>> GetById(int id)
    {
        var categoriaServicioResult = await categoriasServiciosService.Buscar(id);

        if (categoriaServicioResult.IsFailure)
        {
            return BadRequest(categoriaServicioResult.Error);
        }

        if (categoriaServicioResult.Value == null)
        {
            return NotFound();
        }

        return Ok(categoriaServicioResult.Value.Adapt<CategoriaServicioDto>());
    }

    // POST: api/CategoriasServicios
    [HttpPost]
    public async Task<ActionResult<CategoriaServicioDto>> Post([FromBody] CategoriaServicioDto categoriaServicioDto)
    {
        var categoriaServicio = categoriaServicioDto.Adapt<CategoriasServicios>();

        if (!TryValidateModel(categoriaServicio))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await categoriasServiciosService.Guardar(categoriaServicio);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(categoriaServicio.Adapt<CategoriaServicioDto>());
    }

    // PUT: api/CategoriasServicios/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CategoriaServicioDto categoriaServicioDto)
    {
        var categoriaServicio = categoriaServicioDto.Adapt<CategoriasServicios>();

        if (!TryValidateModel(categoriaServicio))
        {
            return ValidationProblem(ModelState);
        }

        if (id != categoriaServicio.CategoriaServicioId)
        {
            return BadRequest();
        }

        var categoriaServicioActual = await categoriasServiciosService.Buscar(id);

        if (categoriaServicioActual.IsFailure)
        {
            return BadRequest(categoriaServicioActual.Error);
        }

        if (categoriaServicioActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await categoriasServiciosService.Guardar(categoriaServicio);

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

    // DELETE: api/CategoriasServicios/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoriaServicio = await categoriasServiciosService.Buscar(id);

        if (categoriaServicio.IsFailure)
        {
            return BadRequest(categoriaServicio.Error);
        }

        if (categoriaServicio.Value == null)
        {
            return NotFound();
        }

        var resultado = await categoriasServiciosService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar la categoría porque tiene servicios asociados.");
        }

        return NoContent();
    }
}
