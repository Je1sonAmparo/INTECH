using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class CotizacionesDetalleTests
{
    [Fact]
    public void Validar_DetalleCompleto_EsValido()
    {
        // Arrange
        var detalle = new CotizacionesDetalle
        {
            ServicioId = 1,
            ArticuloId = 1,
            Cantidad = 3,
            Precio = 150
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
        var detalle = new CotizacionesDetalle
        {
            ServicioId = 1,
            ArticuloId = 0,
            Cantidad = 3,
            Precio = 150
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un artículo");
    }

    [Fact]
    public void Validar_CantidadCero_RetornaError()
    {
        // Arrange
        var detalle = new CotizacionesDetalle
        {
            ServicioId = 1,
            ArticuloId = 1,
            Cantidad = 0,
            Precio = 150
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Cantidad"));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    public void Validar_Precio_NoPuedeSerNegativo(double precio, bool esperado)
    {
        // Arrange
        var detalle = new CotizacionesDetalle
        {
            ServicioId = 1,
            ArticuloId = 1,
            Cantidad = 3,
            Precio = precio
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }
}
