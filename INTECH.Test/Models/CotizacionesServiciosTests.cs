using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class CotizacionesServiciosTests
{
    [Fact]
    public void Validar_ServicioCotizadoCompleto_EsValido()
    {
        // Arrange
        var cotizacionServicio = new CotizacionesServicios
        {
            ServicioId = 1,
            Precio = 3500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cotizacionServicio, new ValidationContext(cotizacionServicio), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinServicio_RetornaError()
    {
        // Arrange
        var cotizacionServicio = new CotizacionesServicios
        {
            ServicioId = 0,
            Precio = 3500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cotizacionServicio, new ValidationContext(cotizacionServicio), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un servicio");
    }

    [Fact]
    public void Validar_PrecioNegativo_RetornaError()
    {
        // Arrange
        var cotizacionServicio = new CotizacionesServicios
        {
            ServicioId = 1,
            Precio = -1
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cotizacionServicio, new ValidationContext(cotizacionServicio), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "El precio no puede ser negativo");
    }
}
