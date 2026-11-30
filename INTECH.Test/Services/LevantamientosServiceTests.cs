using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class LevantamientosServiceTests
{
    [Fact]
    public async Task Guardar_LevantamientoDeSolicitudActiva_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 2);
        var sut = new LevantamientosService(factory);
        var levantamiento = new Levantamientos
        {
            SolicitudId = solicitudId,
            TensionMedida = 120,
            BreakerPrincipal = 60,
            ConsumoMensual = 450
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(levantamiento);

        // Assert
        Assert.True(resultado.Value);
        Assert.True(levantamiento.LevantamientoId > 0);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(10)]
    public async Task Guardar_SolicitudFinalizadaOCancelada_NoLoInserta(int estadoSolicitudId)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, estadoSolicitudId);
        var sut = new LevantamientosService(factory);
        var levantamiento = new Levantamientos
        {
            SolicitudId = solicitudId,
            TensionMedida = 120
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(levantamiento);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Guardar_SolicitudConLevantamiento_NoPermiteDuplicado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 2);
        var sut = new LevantamientosService(factory);
        await sut.Guardar(new Levantamientos { SolicitudId = solicitudId, TensionMedida = 120 });
        var duplicado = new Levantamientos
        {
            SolicitudId = solicitudId,
            TensionMedida = 240
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(duplicado);

        // Assert
        Assert.False(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        Assert.Equal(1, await contexto.Levantamientos.CountAsync());
    }

    [Fact]
    public async Task Guardar_LevantamientoExistente_GuardaSusDetalles()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 2);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var sut = new LevantamientosService(factory);
        var levantamiento = new Levantamientos { SolicitudId = solicitudId, TensionMedida = 120 };
        await sut.Guardar(levantamiento);
        var modificado = new Levantamientos
        {
            LevantamientoId = levantamiento.LevantamientoId,
            SolicitudId = solicitudId,
            TensionMedida = 240,
            EsBorrador = true
        };
        modificado.LevantamientosDetalle.Add(new LevantamientosDetalle
        {
            ServicioId = servicioId,
            Ubicacion = "Habitación principal",
            DistanciaRecorrido = 4.5
        });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(modificado);

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(levantamiento.LevantamientoId)).Value;
        Assert.NotNull(guardado);
        Assert.Equal(240, guardado.TensionMedida);
        Assert.Single(guardado.LevantamientosDetalle);
    }

    [Fact]
    public async Task Eliminar_LevantamientoSinDetalles_LoMarcaComoEliminado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 2);
        var sut = new LevantamientosService(factory);
        var levantamiento = new Levantamientos { SolicitudId = solicitudId, TensionMedida = 120 };
        await sut.Guardar(levantamiento);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(levantamiento.LevantamientoId);

        // Assert
        Assert.True(resultado.Value);
        Assert.Null((await sut.Buscar(levantamiento.LevantamientoId)).Value);
    }

    [Fact]
    public async Task Eliminar_LevantamientoEnBorrador_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 2);
        var sut = new LevantamientosService(factory);
        var levantamiento = new Levantamientos { SolicitudId = solicitudId, TensionMedida = 120, EsBorrador = true };
        await sut.Guardar(levantamiento);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(levantamiento.LevantamientoId);

        // Assert
        Assert.False(resultado.Value);
    }
}
