using Mapster;
using Microsoft.AspNetCore.Mvc;
using INTECH.API.DTOs;
using INTECH.Models;
using INTECH.Services;

namespace INTECH.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientesController(ClientesService clientesService) : ControllerBase
{
    // GET: api/Clientes
    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> Get()
    {
        var clientesResult = await clientesService.GetList(c => true);

        if (clientesResult.IsFailure)
        {
            return BadRequest(clientesResult.Error);
        }

        return Ok(clientesResult.Value.Adapt<List<ClienteDto>>());
    }

    // GET: api/Clientes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> GetById(int id)
    {
        var clienteResult = await clientesService.Buscar(id);

        if (clienteResult.IsFailure)
        {
            return BadRequest(clienteResult.Error);
        }

        if (clienteResult.Value == null)
        {
            return NotFound();
        }

        return Ok(clienteResult.Value.Adapt<ClienteDto>());
    }

    // POST: api/Clientes
    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Post([FromBody] ClienteDto clienteDto)
    {
        var cliente = clienteDto.Adapt<Clientes>();

        if (cliente.ClienteId != 0)
        {
            return BadRequest("Para crear un registro el ClienteId debe ser 0.");
        }

        if (!TryValidateModel(cliente))
        {
            return ValidationProblem(ModelState);
        }

        var resultado = await clientesService.Guardar(cliente);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var guardado = (Aplicada1.Core.Result<bool>)resultado;
        if (!guardado.Value)
        {
            return Conflict("No se pudo guardar el registro.");
        }

        return Ok(cliente.Adapt<ClienteDto>());
    }

    // PUT: api/Clientes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] ClienteDto clienteDto)
    {
        var cliente = clienteDto.Adapt<Clientes>();

        if (!TryValidateModel(cliente))
        {
            return ValidationProblem(ModelState);
        }

        if (id != cliente.ClienteId)
        {
            return BadRequest();
        }

        var clienteActual = await clientesService.Buscar(id);

        if (clienteActual.IsFailure)
        {
            return BadRequest(clienteActual.Error);
        }

        if (clienteActual.Value == null)
        {
            return NotFound();
        }

        var resultado = await clientesService.Guardar(cliente);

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

    // DELETE: api/Clientes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await clientesService.Buscar(id);

        if (cliente.IsFailure)
        {
            return BadRequest(cliente.Error);
        }

        if (cliente.Value == null)
        {
            return NotFound();
        }

        var resultado = await clientesService.Eliminar(id);

        if (resultado.IsFailure)
        {
            return BadRequest(resultado.Error);
        }

        var eliminacion = (Aplicada1.Core.Result<bool>)resultado;
        if (!eliminacion.Value)
        {
            return Conflict("No se puede eliminar el cliente porque tiene solicitudes asociadas.");
        }

        return NoContent();
    }
}
