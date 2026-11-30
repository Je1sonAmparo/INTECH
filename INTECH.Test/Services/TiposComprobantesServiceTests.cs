using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;

namespace INTECH.Test.Services;

public class TiposComprobantesServiceTests
{
    [Fact]
    public async Task GetList_CatalogoFijo_RetornaLosDosTipos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new TiposComprobantesService(factory);

        // Act
        var resultado = await sut.GetList(t => true);

        // Assert
        Assert.Equal(2, resultado.Value.Count);
    }

    [Fact]
    public async Task Buscar_TipoInexistente_RetornaNull()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new TiposComprobantesService(factory);

        // Act
        var resultado = await sut.Buscar(99);

        // Assert
        Assert.Null(resultado.Value);
    }

    [Fact]
    public async Task Eliminar_TipoUsadoEnUnCobro_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        await new CobrosService(factory).Guardar(new Cobros
        {
            Fecha = DatosPrueba.FechaFija,
            CotizacionId = cotizacionId,
            TipoComprobanteId = 1,
            Monto = 4130
        });
        var sut = new TiposComprobantesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(1);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Guardar_TipoExistente_ModificaElNombre()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new TiposComprobantesService(factory);
        var tipoComprobante = new TiposComprobantes
        {
            TipoComprobanteId = 2,
            Nombre = "Crédito Fiscal"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(tipoComprobante);

        // Assert
        Assert.True(resultado.Value);
        var modificado = (await sut.Buscar(2)).Value;
        Assert.NotNull(modificado);
        Assert.Equal("Crédito Fiscal", modificado.Nombre);
    }
}
