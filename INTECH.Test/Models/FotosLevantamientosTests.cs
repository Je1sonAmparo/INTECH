using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class FotosLevantamientosTests
{
    [Fact]
    public void Validar_FotoCompleta_EsValida()
    {
        // Arrange
        var foto = new FotosLevantamientos
        {
            DetalleId = 1,
            NombreArchivo = "panel.jpg",
            TipoContenido = "image/jpeg",
            Contenido = new byte[] { 1, 2, 3 }
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(foto, new ValidationContext(foto), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinNombreDeArchivo_RetornaError()
    {
        // Arrange
        var foto = new FotosLevantamientos
        {
            DetalleId = 1,
            NombreArchivo = "",
            TipoContenido = "image/jpeg",
            Contenido = new byte[] { 1, 2, 3 }
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(foto, new ValidationContext(foto), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("NombreArchivo"));
    }

    [Fact]
    public void Validar_SinTipoDeContenido_RetornaError()
    {
        // Arrange
        var foto = new FotosLevantamientos
        {
            DetalleId = 1,
            NombreArchivo = "panel.jpg",
            TipoContenido = "",
            Contenido = new byte[] { 1, 2, 3 }
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(foto, new ValidationContext(foto), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("TipoContenido"));
    }
}
