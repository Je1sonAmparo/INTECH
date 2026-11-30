using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class ArticulosServiceTests
{
    [Fact]
    public async Task Guardar_ArticuloNuevo_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new ArticulosService(factory);
        var articulo = new Articulos
        {
            CategoriaArticuloId = 4,
            Nombre = "Breaker 20A",
            Descripcion = "Breaker de un polo",
            Marca = "Square D",
            Existencia = 25,
            Precio = 450
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(articulo);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        Assert.Equal(1, await contexto.Articulos.CountAsync());
    }

    [Fact]
    public async Task Guardar_ArticuloExistente_ModificaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new ArticulosService(factory);
        var articulo = (await sut.Buscar(articuloId)).Value;
        Assert.NotNull(articulo);
        articulo.Existencia = 40;

        // Act
        var resultado = (Result<bool>)await sut.Guardar(articulo);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var modificado = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(40, modificado.Existencia);
    }

    [Fact]
    public async Task ExisteNombre_NombreRepetido_RetornaTrue()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearArticuloAsync(factory, 10, "Cable THHN #12");
        var sut = new ArticulosService(factory);

        // Act
        var existe = await sut.ExisteNombre("Cable THHN #12", 0);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Eliminar_ArticuloSinEntradas_LoMarcaComoEliminado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory);
        var sut = new ArticulosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(articuloId);

        // Assert
        Assert.True(resultado.Value);
        var buscado = await sut.Buscar(articuloId);
        Assert.Null(buscado.Value);
    }

    [Fact]
    public async Task Eliminar_ArticuloConEntradas_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory);
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        await using (var contexto = factory.CreateDbContext())
        {
            var entrada = new Entradas
            {
                ProveedorId = proveedorId,
                Fecha = DatosPrueba.FechaFija,
                Concepto = "Compra de cables",
                Total = 600
            };
            entrada.EntradasDetalle.Add(new EntradasDetalle { ArticuloId = articuloId, Cantidad = 5, Costo = 120 });
            contexto.Entradas.Add(entrada);
            await contexto.SaveChangesAsync();
        }
        var sut = new ArticulosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(articuloId);

        // Assert
        Assert.False(resultado.Value);
    }
}
