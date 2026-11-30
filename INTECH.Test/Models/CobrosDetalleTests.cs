using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class CobrosDetalleTests
{
    [Fact]
    public void Validar_PagoCompleto_EsValido()
    {
        // Arrange
        var detalle = new CobrosDetalle
        {
            Fecha = new DateTime(2026, 12, 1),
            MetodoPagoId = 1,
            Monto = 2000
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinMetodoPago_RetornaError()
    {
        // Arrange
        var detalle = new CobrosDetalle
        {
            Fecha = new DateTime(2026, 12, 1),
            MetodoPagoId = 0,
            Monto = 2000
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un método de pago");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-200)]
    public void Validar_MontoNoPositivo_RetornaError(double monto)
    {
        // Arrange
        var detalle = new CobrosDetalle
        {
            Fecha = new DateTime(2026, 12, 1),
            MetodoPagoId = 1,
            Monto = monto
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "El monto debe ser mayor que cero");
    }
}
