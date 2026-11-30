using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class OrdenesTrabajoTests
{
    [Fact]
    public void Validar_OrdenCompleta_EsValida()
    {
        // Arrange
        var orden = new OrdenesTrabajo
        {
            CotizacionId = 1,
            Observaciones = "Trabajo realizado sin inconvenientes"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(orden, new ValidationContext(orden), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinCotizacion_RetornaError()
    {
        // Arrange
        var orden = new OrdenesTrabajo
        {
            CotizacionId = 0
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(orden, new ValidationContext(orden), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar una cotización");
    }

    [Theory]
    [InlineData(1000, true)]
    [InlineData(1001, false)]
    public void Validar_LargoDeLasObservacionesDelCliente_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var orden = new OrdenesTrabajo
        {
            CotizacionId = 1,
            ObservacionesCliente = new string('c', largo)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(orden, new ValidationContext(orden), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Crear_OrdenNueva_NoEstaRealizada()
    {
        // Arrange
        var orden = new OrdenesTrabajo();

        // Act
        var fechaRealizacion = orden.FechaRealizacion;

        // Assert
        Assert.Null(fechaRealizacion);
    }
}
