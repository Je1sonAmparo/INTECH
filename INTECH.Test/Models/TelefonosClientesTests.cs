using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class TelefonosClientesTests
{
    [Fact]
    public void Validar_TelefonoCompleto_EsValido()
    {
        // Arrange
        var telefono = new TelefonosClientes
        {
            ClienteId = 1,
            Numero = "809-555-1234",
            EsPrincipal = true
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(telefono, new ValidationContext(telefono), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinNumero_RetornaError()
    {
        // Arrange
        var telefono = new TelefonosClientes
        {
            ClienteId = 1,
            Numero = ""
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(telefono, new ValidationContext(telefono), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Numero"));
    }

    [Theory]
    [InlineData(16, true)]
    [InlineData(17, false)]
    public void Validar_LargoDelNumero_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var telefono = new TelefonosClientes
        {
            ClienteId = 1,
            Numero = new string('8', largo)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(telefono, new ValidationContext(telefono), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }
}
