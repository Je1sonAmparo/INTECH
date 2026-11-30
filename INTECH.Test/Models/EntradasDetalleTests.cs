using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class EntradasDetalleTests
{
    [Fact]
    public void Validar_DetalleCompleto_EsValido()
    {
        // Arrange
        var detalle = new EntradasDetalle
        {
            ArticuloId = 1,
            Cantidad = 5,
            Costo = 120
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinArticulo_RetornaError()
    {
        // Arrange
        var detalle = new EntradasDetalle
        {
            ArticuloId = 0,
            Cantidad = 5,
            Costo = 120
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un artículo");
    }

    [Theory]
    [InlineData(1, 0.01, true)]
    [InlineData(0, 120, false)]
    [InlineData(5, 0, false)]
    public void Validar_CantidadYCosto_DebenSerMayoresQueCero(int cantidad, double costo, bool esperado)
    {
        // Arrange
        var detalle = new EntradasDetalle
        {
            ArticuloId = 1,
            Cantidad = cantidad,
            Costo = costo
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }
}
