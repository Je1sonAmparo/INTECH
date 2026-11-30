using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class ClientesServiceTests
{
    [Fact]
    public async Task Guardar_ClienteNuevo_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new ClientesService(factory);
        var cliente = new Clientes
        {
            Nombre = "María Rodríguez",
            Correo = "maria@correo.com",
            RncCedula = "40298765432",
            Direccion = "Calle Castillo #5"
        };
        cliente.TelefonosClientes.Add(new TelefonosClientes { Numero = "809-555-1234", EsPrincipal = true });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(cliente);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var guardado = await contexto.Clientes
            .Include(c => c.TelefonosClientes)
            .SingleAsync();
        Assert.Equal("María Rodríguez", guardado.Nombre);
        Assert.Single(guardado.TelefonosClientes);
    }

    [Fact]
    public async Task Guardar_ClienteExistente_ModificaDatosYTelefonos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var sut = new ClientesService(factory);
        var cliente = new Clientes
        {
            ClienteId = clienteId,
            Nombre = "Juan Pérez Gómez",
            Correo = "juanp@correo.com",
            RncCedula = "40212345678",
            Direccion = "Calle Duarte #10"
        };
        cliente.TelefonosClientes.Add(new TelefonosClientes { Numero = "829-111-2222", EsPrincipal = true });
        cliente.TelefonosClientes.Add(new TelefonosClientes { Numero = "849-333-4444" });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(cliente);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var modificado = await contexto.Clientes
            .Include(c => c.TelefonosClientes)
            .SingleAsync(c => c.ClienteId == clienteId);
        Assert.Equal("Juan Pérez Gómez", modificado.Nombre);
        Assert.Equal("juanp@correo.com", modificado.Correo);
        Assert.Equal(2, modificado.TelefonosClientes.Count);
    }

    [Fact]
    public async Task ExisteRncCedula_RncRegistrado_RetornaTrue()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearClienteAsync(factory, "40212345678");
        var sut = new ClientesService(factory);

        // Act
        var existe = await sut.ExisteRncCedula("40212345678");

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task ExisteRncCedula_RncNoRegistrado_RetornaFalse()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearClienteAsync(factory, "40212345678");
        var sut = new ClientesService(factory);

        // Act
        var existe = await sut.ExisteRncCedula("00100000001");

        // Assert
        Assert.False(existe);
    }

    [Fact]
    public async Task ExisteSolicitud_ClienteConSolicitud_RetornaTrue()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new ClientesService(factory);

        // Act
        var existe = await sut.ExisteSolicitud(clienteId);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Buscar_ClienteExistente_RetornaCliente()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var sut = new ClientesService(factory);

        // Act
        var resultado = await sut.Buscar(clienteId);

        // Assert
        Assert.NotNull(resultado.Value);
        Assert.Equal("Juan Pérez", resultado.Value.Nombre);
    }

    [Fact]
    public async Task Buscar_ClienteInexistente_RetornaNull()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new ClientesService(factory);

        // Act
        var resultado = await sut.Buscar(99);

        // Assert
        Assert.Null(resultado.Value);
    }

    [Fact]
    public async Task GetList_ConCriterio_RetornaSoloLosQueCumplen()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearClienteAsync(factory, "40211111111");
        await DatosPrueba.CrearClienteAsync(factory, "40222222222");
        var sut = new ClientesService(factory);

        // Act
        var resultado = await sut.GetList(c => c.RncCedula == "40222222222");

        // Assert
        Assert.Single(resultado.Value);
    }

    [Fact]
    public async Task Eliminar_ClienteSinSolicitudes_LoMarcaComoEliminado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var sut = new ClientesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(clienteId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var cliente = await contexto.Clientes.SingleAsync(c => c.ClienteId == clienteId);
        Assert.True(cliente.IsDeleted);
    }

    [Fact]
    public async Task Eliminar_ClienteConSolicitudes_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new ClientesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(clienteId);

        // Assert
        Assert.False(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var cliente = await contexto.Clientes.SingleAsync(c => c.ClienteId == clienteId);
        Assert.False(cliente.IsDeleted);
    }
}
