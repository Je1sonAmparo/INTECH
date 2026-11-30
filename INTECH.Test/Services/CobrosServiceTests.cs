using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class CobrosServiceTests
{
    [Fact]
    public async Task Guardar_CobroNuevo_LoInsertaConSusPagos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var sut = new CobrosService(factory);
        var cobro = new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130
        };
        cobro.CobrosDetalle.Add(new CobrosDetalle { Fecha = DatosPrueba.FechaFija, MetodoPagoId = 1, Monto = 2000 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(cobro);

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(cobro.CobroId)).Value;
        Assert.NotNull(guardado);
        Assert.Single(guardado.CobrosDetalle);
    }

    [Fact]
    public async Task Guardar_CobroExistente_ReemplazaLosPagos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var sut = new CobrosService(factory);
        var cobro = new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130
        };
        cobro.CobrosDetalle.Add(new CobrosDetalle { Fecha = DatosPrueba.FechaFija, MetodoPagoId = 1, Monto = 2000 });
        await sut.Guardar(cobro);
        var modificado = new Cobros
        {
            CobroId = cobro.CobroId,
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 2,
            Monto = 4130,
            FechaFinalizacion = new DateTime(2026, 12, 5)
        };
        modificado.CobrosDetalle.Add(new CobrosDetalle { Fecha = DatosPrueba.FechaFija, MetodoPagoId = 1, Monto = 2000 });
        modificado.CobrosDetalle.Add(new CobrosDetalle { Fecha = new DateTime(2026, 12, 5), MetodoPagoId = 2, Monto = 2130 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(modificado);

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(cobro.CobroId)).Value;
        Assert.NotNull(guardado);
        Assert.Equal(2, guardado.TipoComprobanteId);
        Assert.Equal(2, guardado.CobrosDetalle.Count);
        Assert.Equal(4130, guardado.CobrosDetalle.Sum(d => d.Monto));
    }

    [Fact]
    public async Task ExisteCotizacion_CotizacionYaCobrada_RetornaTrue()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var sut = new CobrosService(factory);
        await sut.Guardar(new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130
        });

        // Act
        var existe = await sut.ExisteCotizacion(cotizacionId, 0);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Eliminar_CobroSinFinalizar_LoMarcaComoEliminado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var sut = new CobrosService(factory);
        var cobro = new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130
        };
        await sut.Guardar(cobro);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(cobro.CobroId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var eliminado = await contexto.Cobros.SingleAsync(c => c.CobroId == cobro.CobroId);
        Assert.True(eliminado.IsDeleted);
    }

    [Fact]
    public async Task Eliminar_CobroFinalizado_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var sut = new CobrosService(factory);
        var cobro = new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130,
            FechaFinalizacion = new DateTime(2026, 12, 5)
        };
        await sut.Guardar(cobro);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(cobro.CobroId);

        // Assert
        Assert.False(resultado.Value);
    }
}
