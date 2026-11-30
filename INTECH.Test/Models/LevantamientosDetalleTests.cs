using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class LevantamientosDetalleTests
{
    [Fact]
    public void Validar_DetalleCompleto_EsValido()
    {
        // Arrange
        var detalle = new LevantamientosDetalle
        {
            ServicioId = 1,
            Ubicacion = "Habitación principal",
            DistanciaRecorrido = 4.5,
            EspacioDisponible = "Pared exterior libre",
            DescripcionTecnica = "Se requiere breaker de 20 amperios"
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
        var detalle = new LevantamientosDetalle
        {
            ServicioId = 0,
            DistanciaRecorrido = 4.5
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un servicio");
    }

    [Fact]
    public void Validar_DistanciaNegativa_RetornaError()
    {
        // Arrange
        var detalle = new LevantamientosDetalle
        {
            ServicioId = 1,
            DistanciaRecorrido = -1
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "La distancia no puede ser negativa");
    }

    [Theory]
    [InlineData(150, true)]
    [InlineData(151, false)]
    public void Validar_LargoDeLaUbicacion_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var detalle = new LevantamientosDetalle
        {
            ServicioId = 1,
            Ubicacion = new string('u', largo)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(detalle, new ValidationContext(detalle), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Crear_DetalleNuevo_EsViable()
    {
        // Arrange
        var detalle = new LevantamientosDetalle();

        // Act
        var viable = detalle.Viable;

        // Assert
        Assert.True(viable);
    }
}
