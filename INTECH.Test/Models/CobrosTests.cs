using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class CobrosTests
{
    [Fact]
    public void Validar_CobroCompleto_EsValido()
    {
        // Arrange
        var cobro = new Cobros
        {
            Fecha = new DateTime(2026, 12, 1),
            CotizacionId = 1,
            TipoComprobanteId = 1,
            Monto = 4130
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cobro, new ValidationContext(cobro), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_SinCotizacion_RetornaError()
    {
        // Arrange
        var cobro = new Cobros
        {
            Fecha = new DateTime(2026, 12, 1),
            CotizacionId = 0,
            TipoComprobanteId = 1,
            Monto = 4130
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cobro, new ValidationContext(cobro), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar una cotización");
    }

    [Fact]
    public void Validar_SinTipoComprobante_RetornaError()
    {
        // Arrange
        var cobro = new Cobros
        {
            Fecha = new DateTime(2026, 12, 1),
            CotizacionId = 1,
            TipoComprobanteId = 0,
            Monto = 4130
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cobro, new ValidationContext(cobro), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar un tipo de comprobante");
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    public void Validar_Monto_NoPuedeSerNegativo(double monto, bool esperado)
    {
        // Arrange
        var cobro = new Cobros
        {
            Fecha = new DateTime(2026, 12, 1),
            CotizacionId = 1,
            TipoComprobanteId = 1,
            Monto = monto
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cobro, new ValidationContext(cobro), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Crear_CobroNuevo_NoEstaFinalizado()
    {
        // Arrange
        var cobro = new Cobros();

        // Act
        var fechaFinalizacion = cobro.FechaFinalizacion;

        // Assert
        Assert.Null(fechaFinalizacion);
    }
}
