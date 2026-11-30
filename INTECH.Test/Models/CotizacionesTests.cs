using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class CotizacionesTests
{
    [Fact]
    public void Validar_CotizacionCompleta_EsValida()
    {
        // Arrange
        var cotizacion = new Cotizaciones
        {
            SolicitudId = 1,
            Fecha = new DateTime(2026, 12, 1),
            Total = 4130
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cotizacion, new ValidationContext(cotizacion), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_SinSolicitud_RetornaError()
    {
        // Arrange
        var cotizacion = new Cotizaciones
        {
            SolicitudId = 0,
            Fecha = new DateTime(2026, 12, 1),
            Total = 4130
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cotizacion, new ValidationContext(cotizacion), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar una solicitud");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validar_TotalNoPositivo_RetornaError(double total)
    {
        // Arrange
        var cotizacion = new Cotizaciones
        {
            SolicitudId = 1,
            Fecha = new DateTime(2026, 12, 1),
            Total = total
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(cotizacion, new ValidationContext(cotizacion), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Total"));
    }

    [Fact]
    public void Crear_CotizacionNueva_TieneItbisDeDieciocho()
    {
        // Arrange
        var cotizacion = new Cotizaciones();

        // Act
        var itbis = cotizacion.PorcentajeItbis;

        // Assert
        Assert.Equal(18, itbis);
        Assert.Equal("", cotizacion.MotivoRechazo);
    }
}
