using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class FotosOrdenesTrabajoTests
{
    [Fact]
    public void Validar_FotoCompleta_EsValida()
    {
        // Arrange
        var foto = new FotosOrdenesTrabajo
        {
            DetalleId = 1,
            NombreArchivo = "instalacion.png",
            TipoContenido = "image/png",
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
        var foto = new FotosOrdenesTrabajo
        {
            DetalleId = 1,
            NombreArchivo = "",
            TipoContenido = "image/png",
            Contenido = new byte[] { 1, 2, 3 }
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(foto, new ValidationContext(foto), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("NombreArchivo"));
    }
}
