using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;

namespace INTECH.Test.Services;

public class MetodosPagoServiceTests
{
    [Fact]
    public async Task GetList_CatalogoFijo_RetornaLosCuatroMetodos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new MetodosPagoService(factory);

        // Act
        var resultado = await sut.GetList(m => true);

        // Assert
        Assert.Equal(4, resultado.Value.Count);
    }

    [Fact]
    public async Task Buscar_MetodoEfectivo_RetornaElMetodo()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new MetodosPagoService(factory);

        // Act
        var resultado = await sut.Buscar(1);

        // Assert
        Assert.NotNull(resultado.Value);
        Assert.Equal("Efectivo", resultado.Value.Nombre);
    }

    [Fact]
    public async Task Eliminar_MetodoUsadoEnUnPago_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var cobro = new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130
        };
        cobro.CobrosDetalle.Add(new CobrosDetalle { Fecha = DatosPrueba.FechaFija, MetodoPagoId = 2, Monto = 4130 });
        await new CobrosService(factory).Guardar(cobro);
        var sut = new MetodosPagoService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(2);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Eliminar_MetodoSinPagos_LoBorra()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new MetodosPagoService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(3);

        // Assert
        Assert.True(resultado.Value);
        Assert.Null((await sut.Buscar(3)).Value);
    }
}
