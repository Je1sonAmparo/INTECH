using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class SolicitudesTests
{
    [Fact]
    public void Validar_SolicitudCompleta_EsValida()
    {
        // Arrange
        var solicitud = new Solicitudes
        {
            ClienteId = 1,
            Direccion = "Calle Duarte #10",
            FechaSolicitud = new DateTime(2026, 12, 1)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Validar_SinCliente_RetornaError(int clienteId)
    {
        // Arrange
        var solicitud = new Solicitudes
        {
            ClienteId = clienteId,
            Direccion = "Calle Duarte #10",
            FechaSolicitud = new DateTime(2026, 12, 1)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un cliente");
    }

    [Fact]
    public void Validar_SinDireccion_RetornaError()
    {
        // Arrange
        var solicitud = new Solicitudes
        {
            ClienteId = 1,
            Direccion = "",
            FechaSolicitud = new DateTime(2026, 12, 1)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Direccion"));
    }

    [Theory]
    [InlineData(1000, true)]
    [InlineData(1001, false)]
    public void Validar_LargoDeLasObservaciones_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var solicitud = new Solicitudes
        {
            ClienteId = 1,
            Direccion = "Calle Duarte #10",
            ObservacionesCliente = new string('o', largo),
            FechaSolicitud = new DateTime(2026, 12, 1)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Crear_SolicitudNueva_EmpiezaEnEstadoPendiente()
    {
        // Arrange
        var solicitud = new Solicitudes();

        // Act
        var estado = solicitud.EstadoSolicitudId;

        // Assert
        Assert.Equal(1, estado);
    }
}
