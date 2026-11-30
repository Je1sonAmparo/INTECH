using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class AgendasServiceTests
{
    [Fact]
    public async Task Guardar_AgendaValida_LaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new AgendasService(factory);
        var agenda = new Agendas
        {
            SolicitudId = solicitudId,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };
        agenda.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(agenda);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(agenda.AgendaId)).Value;
        Assert.NotNull(guardada);
        Assert.Single(guardada.AgendasTecnicos);
    }

    [Fact]
    public async Task Guardar_AgendaEnDomingo_NoLaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new AgendasService(factory);
        var agenda = new Agendas
        {
            SolicitudId = solicitudId,
            Fecha = new DateTime(2026, 12, 6),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };
        agenda.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(agenda);

        // Assert
        Assert.False(resultado.Value);
    }

    [Theory]
    [InlineData(7, 9)]
    [InlineData(17, 19)]
    [InlineData(11, 10)]
    [InlineData(10, 10)]
    public async Task Guardar_HorarioFueraDeRango_NoLaInserta(int horaInicio, int horaFin)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new AgendasService(factory);
        var agenda = new Agendas
        {
            SolicitudId = solicitudId,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(horaInicio, 0),
            HoraFin = new TimeOnly(horaFin, 0)
        };
        agenda.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(agenda);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Guardar_AgendaSinTecnicos_NoLaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new AgendasService(factory);
        var agenda = new Agendas
        {
            SolicitudId = solicitudId,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(agenda);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Guardar_TecnicoConHorarioOcupado_NoLaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var primeraSolicitud = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var segundaSolicitud = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new AgendasService(factory);
        var primera = new Agendas
        {
            SolicitudId = primeraSolicitud,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };
        primera.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });
        await sut.Guardar(primera);
        var segunda = new Agendas
        {
            SolicitudId = segundaSolicitud,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(10, 0),
            HoraFin = new TimeOnly(12, 0)
        };
        segunda.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(segunda);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Guardar_SolicitudYOrdenALaVez_NoLaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var ordenId = await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId);
        var sut = new AgendasService(factory);
        var agenda = new Agendas
        {
            SolicitudId = solicitudId,
            OrdenTrabajoId = ordenId,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };
        agenda.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });

        // Act
        var resultado = (Result<bool>)await sut.Guardar(agenda);

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task Eliminar_AgendaDeSolicitudPendiente_LaMarcaComoEliminada()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var sut = new AgendasService(factory);
        var agenda = new Agendas
        {
            SolicitudId = solicitudId,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };
        agenda.AgendasTecnicos.Add(new AgendasTecnicos { TecnicoId = "tecnico-1" });
        await sut.Guardar(agenda);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(agenda.AgendaId);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        var eliminada = await contexto.Agendas.SingleAsync(a => a.AgendaId == agenda.AgendaId);
        Assert.True(eliminada.IsDeleted);
    }

    [Fact]
    public async Task Eliminar_AgendaDeOrdenRealizada_NoLaElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var clienteId = await DatosPrueba.CrearClienteAsync(factory);
        var solicitudId = await DatosPrueba.CrearSolicitudAsync(factory, clienteId);
        var cotizacionId = await DatosPrueba.CrearCotizacionAsync(factory, solicitudId);
        var ordenId = await DatosPrueba.CrearOrdenTrabajoAsync(factory, cotizacionId, new DateTime(2026, 12, 3));
        int agendaId;
        await using (var contexto = factory.CreateDbContext())
        {
            var agenda = new Agendas
            {
                OrdenTrabajoId = ordenId,
                Fecha = new DateTime(2026, 12, 2),
                HoraInicio = new TimeOnly(9, 0),
                HoraFin = new TimeOnly(11, 0)
            };
            contexto.Agendas.Add(agenda);
            await contexto.SaveChangesAsync();
            agendaId = agenda.AgendaId;
        }
        var sut = new AgendasService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(agendaId);

        // Assert
        Assert.False(resultado.Value);
    }
}
