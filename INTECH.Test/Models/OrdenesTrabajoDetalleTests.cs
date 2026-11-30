using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class OrdenesTrabajoDetalleTests
{
    [Fact]
    public void Validar_DetalleConServicio_EsValido()
    {
        // Arrange
        var detalle = new OrdenesTrabajoDetalle
        {
            ServicioId = 1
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
        var detalle = new OrdenesTrabajoDetalle
        {
            ServicioId = 0
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un servicio");
    }
}
