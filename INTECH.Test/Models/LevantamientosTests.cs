using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class LevantamientosTests
{
    [Fact]
    public void Validar_LevantamientoCompleto_EsValido()
    {
        // Arrange
        var levantamiento = new Levantamientos
        {
            SolicitudId = 1,
            TensionMedida = 120,
            BreakerPrincipal = 60,
            ConsumoMensual = 450
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(levantamiento, new ValidationContext(levantamiento), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_SinSolicitud_RetornaError()
    {
        // Arrange
        var levantamiento = new Levantamientos
        {
            SolicitudId = 0,
            TensionMedida = 120,
            BreakerPrincipal = 60,
            ConsumoMensual = 450
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(levantamiento, new ValidationContext(levantamiento), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar una solicitud");
    }

    [Theory]
    [InlineData(-1, 60, 450, "TensionMedida")]
    [InlineData(120, -1, 450, "BreakerPrincipal")]
    [InlineData(120, 60, -1, "ConsumoMensual")]
    public void Validar_MedicionNegativa_RetornaError(int tension, int breaker, int consumo, string campo)
    {
        // Arrange
        var levantamiento = new Levantamientos
        {
            SolicitudId = 1,
            TensionMedida = tension,
            BreakerPrincipal = breaker,
            ConsumoMensual = consumo
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(levantamiento, new ValidationContext(levantamiento), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains(campo));
    }

    [Fact]
    public void Validar_MedicionesEnCero_EsValido()
    {
        // Arrange
        var levantamiento = new Levantamientos
        {
            SolicitudId = 1,
            TensionMedida = 0,
            BreakerPrincipal = 0,
            ConsumoMensual = 0
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(levantamiento, new ValidationContext(levantamiento), errores, true);

        // Assert
        Assert.True(esValido);
    }
}
