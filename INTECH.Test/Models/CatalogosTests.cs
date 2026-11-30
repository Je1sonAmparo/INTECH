using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class CatalogosTests
{
    [Fact]
    public void Validar_CategoriaServicioSinNombre_RetornaError()
    {
        // Arrange
        var categoria = new CategoriasServicios
        {
            Nombre = ""
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(categoria, new ValidationContext(categoria), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Nombre"));
    }

    [Theory]
    [InlineData(80, true)]
    [InlineData(81, false)]
    public void Validar_LargoDelNombreDeCategoriaArticulo_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var categoria = new CategoriasArticulos
        {
            Nombre = new string('c', largo)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(categoria, new ValidationContext(categoria), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Theory]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Validar_LargoDelNombreDeEstadoSolicitud_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var estado = new EstadosSolicitudes
        {
            Nombre = new string('e', largo)
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(estado, new ValidationContext(estado), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Validar_MetodoPagoSinNombre_RetornaError()
    {
        // Arrange
        var metodoPago = new MetodosPago
        {
            Nombre = ""
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(metodoPago, new ValidationContext(metodoPago), errores, true);

        // Assert
        Assert.False(esValido);
    }

    [Fact]
    public void Validar_TipoComprobanteConNombre_EsValido()
    {
        // Arrange
        var tipoComprobante = new TiposComprobantes
        {
            Nombre = "Factura de consumo (B02 / E32)"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(tipoComprobante, new ValidationContext(tipoComprobante), errores, true);

        // Assert
        Assert.True(esValido);
    }
}
