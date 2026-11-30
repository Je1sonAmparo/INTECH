using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class ProveedoresTests
{
    [Fact]
    public void Validar_ProveedorCompleto_EsValido()
    {
        // Arrange
        var proveedor = new Proveedores
        {
            Nombre = "Ferretería Ochoa",
            RncCedula = "131456789",
            Correo = "ventas@ochoa.com",
            Telefono = "809-588-1234",
            Direccion = "Av. Libertad #45"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(proveedor, new ValidationContext(proveedor), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_ProveedorSinTelefono_RetornaError()
    {
        // Arrange
        var proveedor = new Proveedores
        {
            Nombre = "Ferretería Ochoa",
            RncCedula = "131456789",
            Correo = "ventas@ochoa.com",
            Telefono = "",
            Direccion = "Av. Libertad #45"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(proveedor, new ValidationContext(proveedor), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Telefono"));
    }

    [Fact]
    public void Validar_CorreoInvalido_RetornaError()
    {
        // Arrange
        var proveedor = new Proveedores
        {
            Nombre = "Ferretería Ochoa",
            RncCedula = "131456789",
            Correo = "ventas.ochoa.com",
            Telefono = "809-588-1234",
            Direccion = "Av. Libertad #45"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(proveedor, new ValidationContext(proveedor), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Correo"));
    }

    [Theory]
    [InlineData(16, true)]
    [InlineData(17, false)]
    public void Validar_LargoDelTelefono_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var proveedor = new Proveedores
        {
            Nombre = "Ferretería Ochoa",
            RncCedula = "131456789",
            Correo = "ventas@ochoa.com",
            Telefono = new string('8', largo),
            Direccion = "Av. Libertad #45"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(proveedor, new ValidationContext(proveedor), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }
}
