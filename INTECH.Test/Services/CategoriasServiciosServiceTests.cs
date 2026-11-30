using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;

namespace INTECH.Test.Services;

public class CategoriasServiciosServiceTests
{
    [Fact]
    public async Task GetList_CatalogoFijo_RetornaLasDosCategorias()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasServiciosService(factory);

        // Act
        var resultado = await sut.GetList(c => true);

        // Assert
        Assert.Equal(2, resultado.Value.Count);
    }

    [Theory]
    [InlineData(1, "Instalación")]
    [InlineData(2, "Mantenimiento")]
    public async Task Buscar_CategoriaExistente_RetornaSuNombre(int categoriaServicioId, string nombre)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasServiciosService(factory);

        // Act
        var resultado = await sut.Buscar(categoriaServicioId);

        // Assert
        Assert.NotNull(resultado.Value);
        Assert.Equal(nombre, resultado.Value.Nombre);
    }

    [Fact]
    public async Task Guardar_CategoriaNueva_LaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasServiciosService(factory);
        var categoria = new CategoriasServicios
        {
            Nombre = "Reparación"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(categoria);

        // Assert
        Assert.True(resultado.Value);
        Assert.Equal(3, categoria.CategoriaServicioId);
    }

    [Fact]
    public async Task Eliminar_CategoriaConServicios_NoLaElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearServicioAsync(factory);
        var sut = new CategoriasServiciosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(1);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Eliminar_CategoriaSinServicios_LaBorra()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasServiciosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(2);

        // Assert
        Assert.True(resultado.Value);
        Assert.Null((await sut.Buscar(2)).Value);
    }
}
