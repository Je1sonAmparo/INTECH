using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class NotificacionesTests
{
    [Fact]
    public void Validar_NotificacionCompleta_EsValida()
    {
        // Arrange
        var notificacion = new Notificaciones
        {
            UsuarioId = "usuario-1",
            Mensaje = "Tiene una nueva solicitud asignada",
            Url = "/Tecnico/Solicitud/Index",
            Fecha = new DateTime(2026, 12, 1)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(notificacion, new ValidationContext(notificacion), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Theory]
    [InlineData(300, true)]
    [InlineData(301, false)]
    public void Validar_LargoDelMensaje_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var notificacion = new Notificaciones
        {
            UsuarioId = "usuario-1",
            Mensaje = new string('m', largo),
            Url = "/Tecnico/Solicitud/Index",
            Fecha = new DateTime(2026, 12, 1)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(notificacion, new ValidationContext(notificacion), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Crear_NotificacionNueva_NoEstaLeida()
    {
        // Arrange
        var notificacion = new Notificaciones();

        // Act
        var leida = notificacion.Leida;

        // Assert
        Assert.False(leida);
    }
}
