using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ArticulosController(ArticulosService articulosService) : ControllerBase
{
    // GET: api/Articulos
    [HttpGet]
    public async Task<ActionResult<List<ArticuloDto>>> Get()
    {
        var articulosResult = await articulosService.GetList(a => true);

        if (articulosResult.IsFailure)
        {
            return BadRequest(articulosResult.Error);
        }

        return Ok(articulosResult.Value.Adapt<List<ArticuloDto>>());
    }

    // GET: api/Articulos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArticuloDto>> GetById(int id)
    {
        var articuloResult = await articulosService.Buscar(id);

        if (articuloResult.IsFailure)
        {
            return BadRequest(articuloResult.Error);
        }

        if (articuloResult.Value == null)
        {
            return NotFound();
        }

        return Ok(articuloResult.Value.Adapt<ArticuloDto>());
    }

    // POST: api/Articulos
    [HttpPost]
    public async Task<ActionResult<ArticuloDto>> Post([FromBody] ArticuloDto articuloDto)
    {
        var articulo = articuloDto.Adapt<Articulos>();

        if (articulo.ArticuloId != 0)
        {
            return BadRequest("Para crear un registro el ArticuloId debe ser 0.");
        }

        if (!TryValidateModel(articulo))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await articulosService.Guardar(articulo);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(articulo.Adapt<ArticuloDto>());
    }

    // PUT: api/Articulos/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] ArticuloDto articuloDto)
    {
        var articulo = articuloDto.Adapt<Articulos>();

        if (!TryValidateModel(articulo))
        {
            return ValidationProblem(ModelState);
        }

        if (id != articulo.ArticuloId)
        {
            return BadRequest();
        }

        var articuloActual = await articulosService.Buscar(id);

        if (articuloActual.IsFailure)
        {
            return BadRequest(articuloActual.Error);
        }

        if (articuloActual.Value == null)
        {
            return NotFound();
        }

        articulo.Foto = articuloActual.Value.Foto;
        articulo.FotoTipo = articuloActual.Value.FotoTipo;

        var resultado = await articulosService.Guardar(articulo);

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

    // DELETE: api/Articulos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var articulo = await articulosService.Buscar(id);

        if (articulo.IsFailure)
        {
            return BadRequest(articulo.Error);
        }

        if (articulo.Value == null)
        {
            return NotFound();
        }

        var resultado = await articulosService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el artículo porque tiene entradas asociadas.");
        }

        return NoContent();
    }
}
