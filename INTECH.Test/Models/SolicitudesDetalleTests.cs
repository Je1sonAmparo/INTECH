using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class SolicitudesDetalleTests
{
    [Fact]
    public void Validar_DetalleCompleto_EsValido()
    {
        // Arrange
        var detalle = new SolicitudesDetalle
        {
            ServicioId = 1,
            Cantidad = 2
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinServicio_RetornaError()
    {
        // Arrange
        var detalle = new SolicitudesDetalle
        {
            ServicioId = 0,
            Cantidad = 1
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un servicio");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Validar_CantidadNoPositiva_RetornaError(int cantidad)
    {
        // Arrange
        var detalle = new SolicitudesDetalle
        {
            ServicioId = 1,
            Cantidad = cantidad
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Cantidad"));
    }

    [Fact]
    public void Crear_DetalleNuevo_TieneCantidadUno()
    {
        // Arrange
        var detalle = new SolicitudesDetalle();

        // Act
        var cantidad = detalle.Cantidad;

        // Assert
        Assert.Equal(1, cantidad);
    }
}
