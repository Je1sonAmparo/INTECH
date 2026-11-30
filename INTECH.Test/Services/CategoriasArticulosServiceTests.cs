using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;

namespace INTECH.Test.Services;

public class CategoriasArticulosServiceTests
{
    [Fact]
    public async Task GetList_CatalogoFijo_RetornaLasOchoCategorias()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasArticulosService(factory);

        // Act
        var resultado = await sut.GetList(c => true);

        // Assert
        Assert.Equal(8, resultado.Value.Count);
    }

    [Fact]
    public async Task Buscar_CategoriaCables_RetornaLaCategoria()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasArticulosService(factory);

        // Act
        var resultado = await sut.Buscar(1);

        // Assert
        Assert.NotNull(resultado.Value);
        Assert.Equal("Cables", resultado.Value.Nombre);
    }

    [Fact]
    public async Task Guardar_CategoriaExistente_ModificaElNombre()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasArticulosService(factory);
        var categoria = new CategoriasArticulos
        {
            CategoriaArticuloId = 8,
            Nombre = "Insumos varios"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(categoria);

        // Assert
        Assert.True(resultado.Value);
        var modificada = (await sut.Buscar(8)).Value;
        Assert.NotNull(modificada);
        Assert.Equal("Insumos varios", modificada.Nombre);
    }

    [Fact]
    public async Task Eliminar_CategoriaConArticulos_NoLaElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearArticuloAsync(factory);
        var sut = new CategoriasArticulosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(1);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Eliminar_CategoriaSinArticulos_LaBorra()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new CategoriasArticulosService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(7);

        // Assert
        Assert.True(resultado.Value);
        Assert.Null((await sut.Buscar(7)).Value);
    }
}
