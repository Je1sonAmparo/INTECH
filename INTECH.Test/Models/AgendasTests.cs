using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class AgendasTests
{
    [Fact]
    public void Validar_AgendaCompleta_EsValida()
    {
        // Arrange
        var agenda = new Agendas
        {
            SolicitudId = 1,
            Fecha = new DateTime(2026, 12, 1),
            HoraInicio = new TimeOnly(9, 0),
            HoraFin = new TimeOnly(11, 0)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(agenda, new ValidationContext(agenda), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Crear_AgendaNueva_TieneHorarioDeOchoANueve()
    {
        // Arrange
        var agenda = new Agendas();

        // Act
        var horaInicio = agenda.HoraInicio;
        var horaFin = agenda.HoraFin;

        // Assert
        Assert.Equal(new TimeOnly(8, 0), horaInicio);
        Assert.Equal(new TimeOnly(9, 0), horaFin);
    }

    [Fact]
    public void Crear_AgendaNueva_NoTieneSolicitudNiOrden()
    {
        // Arrange
        var agenda = new Agendas();

        // Act
        var solicitudId = agenda.SolicitudId;
        var ordenTrabajoId = agenda.OrdenTrabajoId;

        // Assert
        Assert.Null(solicitudId);
        Assert.Null(ordenTrabajoId);
        Assert.Empty(agenda.AgendasTecnicos);
    }
}
