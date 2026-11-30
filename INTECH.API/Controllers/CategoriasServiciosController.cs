using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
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
}
