using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class ServiciosServiceTests
{
    [Fact]
    public async Task Guardar_ServicioNuevo_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new ServiciosService(factory);
        var servicio = new Servicios
        {
            CategoriaServicioId = 2,
            Nombre = "Mantenimiento preventivo",
            Descripcion = "Limpieza de filtros y serpentines",
            Precio = 1500
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(servicio);

        // Assert
        Assert.True(resultado.Value);
        Assert.True(servicio.ServicioId > 0);
    }

    [Fact]
    public async Task Guardar_ServicioExistente_ModificaElPrecio()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var sut = new ServiciosService(factory);
        var servicio = (await sut.Buscar(servicioId)).Value;
        Assert.NotNull(servicio);
        servicio.Precio = 4000;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(servicio);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var modificado = await contexto.Servicios.SingleAsync(s => s.ServicioId == servicioId);
        Assert.Equal(4000, modificado.Precio);
    }

    [Fact]
    public async Task ExisteNombre_NombreDeOtroServicio_RetornaTrue()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearServicioAsync(factory, "Instalación eléctrica");
        var sut = new ServiciosService(factory);

        // Act
        var existe = await sut.ExisteNombre("Instalación eléctrica", 0);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task ExisteNombre_MismoServicio_RetornaFalse()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var servicioId = await DatosPrueba.CrearServicioAsync(factory, "Instalación eléctrica");
        var sut = new ServiciosService(factory);

        // Act
        var existe = await sut.ExisteNombre("Instalación eléctrica", servicioId);

        // Assert
        Assert.False(existe);
    }

    [Fact]
    public async Task GetList_ServiciosConCategoria_IncluyeLaCategoria()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearServicioAsync(factory);
        var sut = new ServiciosService(factory);

        // Act
        var resultado = await sut.GetList(s => true);

        // Assert
        var servicio = Assert.Single(resultado.Value);
        Assert.Equal("Instalación", servicio.CategoriaServicio.Nombre);
    }

    [Fact]
    public async Task Eliminar_ServicioExistente_NoApareceEnLaLista()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var sut = new ServiciosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(servicioId);

        // Assert
        Assert.True(resultado.Value);
        var lista = await sut.GetList(s => true);
        Assert.Empty(lista.Value);
    }
}
