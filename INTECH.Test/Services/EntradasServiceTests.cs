using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class EntradasServiceTests
{
    [Fact]
    public async Task Guardar_EntradaNueva_SumaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new EntradasService(factory);
        var entrada = new Entradas
        {
            ProveedorId = proveedorId,
            Fecha = DatosPrueba.FechaFija,
            Concepto = "Compra de cables",
            Total = 600
        };
        entrada.EntradasDetalle.Add(new EntradasDetalle { ArticuloId = articuloId, Cantidad = 5, Costo = 120 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(entrada);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(15, articulo.Existencia);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task Guardar_DetalleConCantidadInvalida_NoLaInserta(int cantidad)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new EntradasService(factory);
        var entrada = new Entradas
        {
            ProveedorId = proveedorId,
            Fecha = DatosPrueba.FechaFija,
            Concepto = "Compra de cables",
            Total = 600
        };
        entrada.EntradasDetalle.Add(new EntradasDetalle { ArticuloId = articuloId, Cantidad = cantidad, Costo = 120 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(entrada);

        // Assert
        Assert.False(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        Assert.Equal(0, await contexto.Entradas.CountAsync());
    }

    [Fact]
    public async Task Guardar_EntradaExistente_AjustaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new EntradasService(factory);
        var entrada = new Entradas
        {
            ProveedorId = proveedorId,
            Fecha = DatosPrueba.FechaFija,
            Concepto = "Compra de cables",
            Total = 600
        };
        entrada.EntradasDetalle.Add(new EntradasDetalle { ArticuloId = articuloId, Cantidad = 5, Costo = 120 });
        await sut.Guardar(entrada);
        var modificada = new Entradas
        {
            EntradaId = entrada.EntradaId,
            ProveedorId = proveedorId,
            Fecha = DatosPrueba.FechaFija,
            Concepto = "Compra de cables corregida",
            Total = 240
        };
        modificada.EntradasDetalle.Add(new EntradasDetalle { ArticuloId = articuloId, Cantidad = 2, Costo = 120 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(modificada);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(12, articulo.Existencia);
    }

    [Fact]
    public async Task Eliminar_EntradaExistente_RestaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new EntradasService(factory);
        var entrada = new Entradas
        {
            ProveedorId = proveedorId,
            Fecha = DatosPrueba.FechaFija,
            Concepto = "Compra de cables",
            Total = 600
        };
        entrada.EntradasDetalle.Add(new EntradasDetalle { ArticuloId = articuloId, Cantidad = 5, Costo = 120 });
        await sut.Guardar(entrada);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(entrada.EntradaId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(10, articulo.Existencia);
        Assert.Null((await sut.Buscar(entrada.EntradaId)).Value);
    }

    [Fact]
    public async Task Eliminar_EntradaInexistente_RetornaFalse()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new EntradasService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(50);

        // Assert
        Assert.False(resultado.Value);
    }
}
