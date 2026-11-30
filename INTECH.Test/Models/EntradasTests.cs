using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class EntradasTests
{
    [Fact]
    public void Validar_EntradaCompleta_EsValida()
    {
        // Arrange
        var entrada = new Entradas
        {
            ProveedorId = 1,
            Fecha = new DateTime(2026, 12, 1),
            Concepto = "Compra de cables",
            Total = 1500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(entrada, new ValidationContext(entrada), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_SinProveedor_RetornaError()
    {
        // Arrange
        var entrada = new Entradas
        {
            ProveedorId = 0,
            Fecha = new DateTime(2026, 12, 1),
            Concepto = "Compra de cables",
            Total = 1500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(entrada, new ValidationContext(entrada), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un proveedor");
    }

    [Fact]
    public void Validar_SinConcepto_RetornaError()
    {
        // Arrange
        var entrada = new Entradas
        {
            ProveedorId = 1,
            Fecha = new DateTime(2026, 12, 1),
            Concepto = "",
            Total = 1500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(entrada, new ValidationContext(entrada), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe ingresar un concepto");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Validar_TotalNoPositivo_RetornaError(double total)
    {
        // Arrange
        var entrada = new Entradas
        {
            ProveedorId = 1,
            Fecha = new DateTime(2026, 12, 1),
            Concepto = "Compra de cables",
            Total = total
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(entrada, new ValidationContext(entrada), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Total"));
    }
}
