using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class OrdenesTrabajoServiceTests
{
    [Fact]
    public async Task Guardar_OrdenNueva_LaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var sut = new OrdenesTrabajoService(factory);
        var orden = new OrdenesTrabajo
        {
            CotizacionId = cotizacionId
        };
        orden.OrdenesTrabajoDetalle.Add(new OrdenesTrabajoDetalle { ServicioId = servicioId });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(orden);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(orden.OrdenTrabajoId)).Value;
        Assert.NotNull(guardada);
        Assert.Single(guardada.OrdenesTrabajoDetalle);
    }

    [Fact]
    public async Task Guardar_OrdenExistente_GuardaFechaYFotos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var ordenId = await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId);
        var sut = new OrdenesTrabajoService(factory);
        var orden = new OrdenesTrabajo
        {
            OrdenTrabajoId = ordenId,
            CotizacionId = cotizacionId,
            FechaRealizacion = new DateTime(2026, 12, 3),
            Observaciones = "Equipo instalado y probado"
        };
        var detalle = new OrdenesTrabajoDetalle { ServicioId = servicioId };
        detalle.FotosOrdenesTrabajo.Add(new FotosOrdenesTrabajo
        {
            NombreArchivo = "instalacion.png",
            TipoContenido = "image/png",
            Contenido = new byte[] { 1, 2, 3 }
        });
        orden.OrdenesTrabajoDetalle.Add(detalle);

        // Act
        var resultado = (Result<bool>)await sut.Guardar(orden);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(ordenId)).Value;
        Assert.NotNull(guardada);
        Assert.Equal(new DateTime(2026, 12, 3), guardada.FechaRealizacion);
        Assert.Single(guardada.OrdenesTrabajoDetalle.Single().FotosOrdenesTrabajo);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public async Task ExisteCotizacion_ConOSinLaMismaOrden_RetornaLoEsperado(int ordenTrabajoId, bool esperado)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId);
        var sut = new OrdenesTrabajoService(factory);

        // Act
        var existe = await sut.ExisteCotizacion(cotizacionId, ordenTrabajoId);

        // Assert
        Assert.Equal(esperado, existe);
    }

    [Fact]
    public async Task Eliminar_OrdenSinRealizar_LaMarcaComoEliminada()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var ordenId = await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId);
        var sut = new OrdenesTrabajoService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(ordenId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var orden = await contexto.OrdenesTrabajo.SingleAsync(o => o.OrdenTrabajoId == ordenId);
        Assert.True(orden.IsDeleted);
    }

    [Fact]
    public async Task Eliminar_OrdenRealizada_NoLaElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var ordenId = await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId, new DateTime(2026, 12, 3));
        var sut = new OrdenesTrabajoService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(ordenId);

        // Assert
        Assert.False(resultado.Value);
    }
}
