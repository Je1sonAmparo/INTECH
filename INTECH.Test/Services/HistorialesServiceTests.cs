using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;

namespace INTECH.Test.Services;

public class HistorialesServiceTests
{
    [Fact]
    public async Task Guardar_HistorialNuevo_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new HistorialesService(factory);
        var historial = new Historiales
        {
            SolicitudId = solicitudId,
            EstadoSolicitudId = 2,
            UsuarioId = "usuario-1",
            Fecha = DatosPrueba.FechaFija,
            Descripcion = "La solicitud pasó a En proceso"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(historial);

        // Assert
        Assert.True(resultado.Value);
        var guardado = (await sut.Buscar(historial.HistorialId)).Value;
        Assert.NotNull(guardado);
        Assert.Equal("La solicitud pasó a En proceso", guardado.Descripcion);
    }

    [Fact]
    public async Task GetList_HistorialDeSolicitud_IncluyeEstadoYCliente()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new HistorialesService(factory);
        await sut.Guardar(new Historiales
        {
            SolicitudId = solicitudId,
            EstadoSolicitudId = 2,
            UsuarioId = "usuario-1",
            Fecha = DatosPrueba.FechaFija,
            Descripcion = "La solicitud pasó a En proceso"
        });

        // Act
        var resultado = await sut.GetList(h => h.SolicitudId == solicitudId);

        // Assert
        var historial = Assert.Single(resultado.Value);
        Assert.Equal("En proceso", historial.EstadoSolicitud.Nombre);
        Assert.Equal("Juan Pérez", historial.Solicitud.Cliente.Nombre);
    }

    [Fact]
    public async Task Eliminar_HistorialExistente_LoBorra()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new HistorialesService(factory);
        var historial = new Historiales
        {
            SolicitudId = solicitudId,
            EstadoSolicitudId = 2,
            UsuarioId = "usuario-1",
            Fecha = DatosPrueba.FechaFija,
            Descripcion = "La solicitud pasó a En proceso"
        };
        await sut.Guardar(historial);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(historial.HistorialId);

        // Assert
        Assert.True(resultado.Value);
        Assert.Null((await sut.Buscar(historial.HistorialId)).Value);
    }
}
