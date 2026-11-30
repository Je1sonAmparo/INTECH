using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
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
}
