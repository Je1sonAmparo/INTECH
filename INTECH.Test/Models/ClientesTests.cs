using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class ClientesTests
{
    [Fact]
    public void Validar_ClienteCompleto_EsValido()
    {
        // Arrange
        var cliente = new Clientes
        {
            Nombre = "Juan Pérez",
            Correo = "juan@correo.com",
            RncCedula = "40212345678",
            Direccion = "Calle Duarte #10"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cliente, new ValidationContext(cliente), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_ClienteSinNombre_RetornaError()
    {
        // Arrange
        var cliente = new Clientes
        {
            Nombre = "",
            Correo = "juan@correo.com",
            RncCedula = "40212345678",
            Direccion = "Calle Duarte #10"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cliente, new ValidationContext(cliente), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Nombre"));
    }

    [Theory]
    [InlineData("juancorreo.com")]
    [InlineData("juan@")]
    [InlineData("@correo.com")]
    public void Validar_CorreoInvalido_RetornaError(string correo)
    {
        // Arrange
        var cliente = new Clientes
        {
            Nombre = "Juan Pérez",
            Correo = correo,
            RncCedula = "40212345678",
            Direccion = "Calle Duarte #10"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cliente, new ValidationContext(cliente), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Correo"));
    }

    [Theory]
    [InlineData(13, true)]
    [InlineData(14, false)]
    public void Validar_LargoDelRncCedula_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var cliente = new Clientes
        {
            Nombre = "Juan Pérez",
            Correo = "juan@correo.com",
            RncCedula = new string('1', largo),
            Direccion = "Calle Duarte #10"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cliente, new ValidationContext(cliente), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Crear_ClienteNuevo_NoEstaEliminado()
    {
        // Arrange
        var cliente = new Clientes();

        // Act
        var eliminado = cliente.IsDeleted;

        // Assert
        Assert.False(eliminado);
        Assert.Empty(cliente.TelefonosClientes);
    }
}
