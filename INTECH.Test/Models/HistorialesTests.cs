using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class HistorialesTests
{
    [Fact]
    public void Validar_HistorialCompleto_EsValido()
    {
        // Arrange
        var historial = new Historiales
        {
            SolicitudId = 1,
            EstadoSolicitudId = 2,
            UsuarioId = "usuario-1",
            Fecha = new DateTime(2026, 12, 1),
            Descripcion = "La solicitud pasó a En proceso"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(historial, new ValidationContext(historial), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Theory]
    [InlineData(0, 2, "Debe seleccionar una solicitud")]
    [InlineData(1, 0, "Debe seleccionar un estado")]
    public void Validar_SinSolicitudOEstado_RetornaError(int solicitudId, int estadoSolicitudId, string mensaje)
    {
        // Arrange
        var historial = new Historiales
        {
            SolicitudId = solicitudId,
            EstadoSolicitudId = estadoSolicitudId,
            UsuarioId = "usuario-1",
            Fecha = new DateTime(2026, 12, 1),
            Descripcion = "La solicitud pasó a En proceso"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(historial, new ValidationContext(historial), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == mensaje);
    }

    [Fact]
    public void Validar_SinDescripcion_RetornaError()
    {
        // Arrange
        var historial = new Historiales
        {
            SolicitudId = 1,
            EstadoSolicitudId = 2,
            UsuarioId = "usuario-1",
            Fecha = new DateTime(2026, 12, 1),
            Descripcion = ""
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(historial, new ValidationContext(historial), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Descripcion"));
    }
}
