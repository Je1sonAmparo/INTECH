using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class CotizacionesServiceTests
{
    [Fact]
    public async Task Guardar_CotizacionNueva_DescuentaLosArticulos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new CotizacionesService(factory);
        var cotizacion = new Cotizaciones
        {
            SolicitudId = solicitudId,
            Fecha = DatosPrueba.FechaFija,
            Total = 4130
        };
        cotizacion.CotizacionesServicios.Add(new CotizacionesServicios { ServicioId = servicioId, Precio = 3500 });
        cotizacion.CotizacionesDetalle.Add(new CotizacionesDetalle { ServicioId = servicioId, ArticuloId = articuloId, Cantidad = 3, Precio = 150 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(cotizacion);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(7, articulo.Existencia);
    }

    [Fact]
    public async Task Guardar_CotizacionExistente_RecalculaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new CotizacionesService(factory);
        var cotizacion = new Cotizaciones
        {
            SolicitudId = solicitudId,
            Fecha = DatosPrueba.FechaFija,
            Total = 4130
        };
        cotizacion.CotizacionesDetalle.Add(new CotizacionesDetalle { ServicioId = servicioId, ArticuloId = articuloId, Cantidad = 3, Precio = 150 });
        await sut.Guardar(cotizacion);
        var modificada = new Cotizaciones
        {
            CotizacionId = cotizacion.CotizacionId,
            SolicitudId = solicitudId,
            Fecha = DatosPrueba.FechaFija,
            Total = 4500
        };
        modificada.CotizacionesDetalle.Add(new CotizacionesDetalle { ServicioId = servicioId, ArticuloId = articuloId, Cantidad = 5, Precio = 150 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(modificada);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(5, articulo.Existencia);
    }

    [Fact]
    public async Task ExisteSolicitud_SolicitudCotizada_RetornaTrue()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var sut = new CotizacionesService(factory);

        // Act
        var existe = await sut.ExisteSolicitud(solicitudId);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Eliminar_CotizacionSinOrden_DevuelveArticulosYCambiaEstado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, 4);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new CotizacionesService(factory);
        var cotizacion = new Cotizaciones
        {
            SolicitudId = solicitudId,
            Fecha = DatosPrueba.FechaFija,
            Total = 4130
        };
        cotizacion.CotizacionesDetalle.Add(new CotizacionesDetalle { ServicioId = servicioId, ArticuloId = articuloId, Cantidad = 4, Precio = 150 });
        await sut.Guardar(cotizacion);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(cotizacion.CotizacionId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        var solicitud = await contexto.Solicitudes.SingleAsync(s => s.SolicitudId == solicitudId);
        Assert.Equal(10, articulo.Existencia);
        Assert.Equal(3, solicitud.EstadoSolicitudId);
    }

    [Fact]
    public async Task Eliminar_CotizacionConOrdenDeTrabajo_NoLaElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId);
        var sut = new CotizacionesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(cotizacionId);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task DevolverArticulos_SolicitudCotizada_SumaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        var sut = new CotizacionesService(factory);
        var cotizacion = new Cotizaciones
        {
            SolicitudId = solicitudId,
            Fecha = DatosPrueba.FechaFija,
            Total = 4130
        };
        cotizacion.CotizacionesDetalle.Add(new CotizacionesDetalle { ServicioId = servicioId, ArticuloId = articuloId, Cantidad = 2, Precio = 150 });
        await sut.Guardar(cotizacion);

        // Act
        var resultado = (Result<bool>)await sut.DevolverArticulos(solicitudId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var articulo = await contexto.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(10, articulo.Existencia);
    }

    [Fact]
    public async Task DescontarArticulos_SolicitudCotizada_RestaLaExistencia()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var articuloId = await DatosPrueba.CrearArticuloAsync(factory, 10);
        await using (var contexto = factory.CreateDbContext())
        {
            var cotizacion = new Cotizaciones
            {
                SolicitudId = solicitudId,
                Fecha = DatosPrueba.FechaFija,
                Total = 4130
            };
            cotizacion.CotizacionesDetalle.Add(new CotizacionesDetalle { ServicioId = servicioId, ArticuloId = articuloId, Cantidad = 2, Precio = 150 });
            contexto.Cotizaciones.Add(cotizacion);
            await contexto.SaveChangesAsync();
        }
        var sut = new CotizacionesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.DescontarArticulos(solicitudId);

        // Assert
        Assert.True(resultado.Value);
        await using var verificacion = factory.CreateDbContext();
        var articulo = await verificacion.Articulos.SingleAsync(a => a.ArticuloId == articuloId);
        Assert.Equal(8, articulo.Existencia);
    }
}
