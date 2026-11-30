using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class SolicitudesServiceTests
{
    [Fact]
    public async Task Guardar_SolicitudNueva_LaInsertaConSusServicios()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var servicioId = await DatosPrueba.CrearServicioAsync(factory);
        var sut = new SolicitudesService(factory);
        var solicitud = new Solicitudes
        {
            ClienteId = clienteId,
            Direccion = "Calle Duarte #10",
            FechaSolicitud = DatosPrueba.FechaFija
        };
        solicitud.SolicitudesDetalle.Add(new SolicitudesDetalle { ServicioId = servicioId, Cantidad = 2 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(solicitud);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(solicitud.SolicitudId)).Value;
        Assert.NotNull(guardada);
        Assert.Equal(1, guardada.EstadoSolicitudId);
        Assert.Single(guardada.SolicitudesDetalle);
    }

    [Fact]
    public async Task Guardar_SolicitudExistente_ReemplazaLosServicios()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var servicioUno = await DatosPrueba.CrearServicioAsync(factory, "Instalación eléctrica");
        var servicioDos = await DatosPrueba.CrearServicioAsync(factory, "Mantenimiento de planta");
        var sut = new SolicitudesService(factory);
        var solicitud = new Solicitudes
        {
            SolicitudId = solicitudId,
            ClienteId = clienteId,
            Direccion = "Av. Frank Grullón #3",
            FechaSolicitud = DatosPrueba.FechaFija,
            EstadoSolicitudId = 2
        };
        solicitud.SolicitudesDetalle.Add(new SolicitudesDetalle { ServicioId = servicioUno, Cantidad = 1 });
        solicitud.SolicitudesDetalle.Add(new SolicitudesDetalle { ServicioId = servicioDos, Cantidad = 3 });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(solicitud);

        // Assert
        Assert.True(resultado.Value);
        var modificada = (await sut.Buscar(solicitudId)).Value;
        Assert.NotNull(modificada);
        Assert.Equal("Av. Frank Grullón #3", modificada.Direccion);
        Assert.Equal(2, modificada.EstadoSolicitudId);
        Assert.Equal(2, modificada.SolicitudesDetalle.Count);
    }

    [Fact]
    public async Task GetList_SolicitudesDelCliente_IncluyeClienteYEstado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new SolicitudesService(factory);

        // Act
        var resultado = await sut.GetList(s => s.ClienteId == clienteId);

        // Assert
        var solicitud = Assert.Single(resultado.Value);
        Assert.Equal("Juan Pérez", solicitud.Cliente.Nombre);
        Assert.Equal("Pendiente", solicitud.EstadoSolicitud.Nombre);
    }

    [Fact]
    public async Task Eliminar_SolicitudPendiente_LaEliminaJuntoConSusAgendas()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        await using (var contexto = factory.CreateDbContext())
        {
            contexto.Agendas.Add(new Agendas
            {
                SolicitudId = solicitudId,
                Fecha = DatosPrueba.FechaFija,
                HoraInicio = new TimeOnly(9, 0),
                HoraFin = new TimeOnly(10, 0)
            });
            await contexto.SaveChangesAsync();
        }
        var sut = new SolicitudesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(solicitudId);

        // Assert
        Assert.True(resultado.Value);
        await using var verificacion = factory.CreateDbContext();
        var solicitud = await verificacion.Solicitudes.SingleAsync(s => s.SolicitudId == solicitudId);
        var agenda = await verificacion.Agendas.SingleAsync();
        Assert.True(solicitud.IsDeleted);
        Assert.True(agenda.IsDeleted);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(9)]
    public async Task Eliminar_SolicitudEnProcesoOFinalizada_NoLaElimina(int estadoSolicitudId)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId, estadoSolicitudId);
        var sut = new SolicitudesService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(solicitudId);

        // Assert
        Assert.False(resultado.Value);
    }
}
