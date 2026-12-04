using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;

namespace INTECH.Test.Services;

public class EstadosSolicitudesServiceTests
{
    [Fact]
    public async Task GetList_CatalogoFijo_RetornaLosOnceEstados()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new EstadosSolicitudesService(factory);

        // Act
        var resultado = await sut.GetList(e => true);

        // Assert
        Assert.Equal(11, resultado.Value.Count);
    }

    [Theory]
    [InlineData(1, "Pendiente")]
    [InlineData(9, "Finalizada")]
    [InlineData(10, "Cancelada")]
    [InlineData(11, "Visita cancelada")]
    public async Task Buscar_EstadoExistente_RetornaSuNombre(int estadoSolicitudId, string nombre)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new EstadosSolicitudesService(factory);

        // Act
        var resultado = await sut.Buscar(estadoSolicitudId);

        // Assert
        Assert.NotNull(resultado.Value);
        Assert.Equal(nombre, resultado.Value.Nombre);
    }

    [Fact]
    public async Task Guardar_EstadoNuevo_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new EstadosSolicitudesService(factory);
        var estado = new EstadosSolicitudes
        {
            Nombre = "En garantía"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(estado);

        // Assert
        Assert.True(resultado.Value);
        Assert.Equal(12, estado.EstadoSolicitudId);
    }

    [Fact]
    public async Task Eliminar_EstadoEnUso_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 1);
        var sut = new EstadosSolicitudesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(1);

        // Assert
        Assert.False(resultado.Value);
    }
}
