using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class ServiciosTests
{
    [Fact]
    public void Validar_ServicioCompleto_EsValido()
    {
        // Arrange
        var servicio = new Servicios
        {
            CategoriaServicioId = 1,
            Nombre = "Instalación de aire acondicionado",
            Descripcion = "Instalación de equipo split de 12,000 BTU",
            Precio = 3500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(servicio, new ValidationContext(servicio), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validar_SinCategoria_RetornaError(int categoriaServicioId)
    {
        // Arrange
        var servicio = new Servicios
        {
            CategoriaServicioId = categoriaServicioId,
            Nombre = "Instalación de aire acondicionado",
            Descripcion = "Instalación de equipo split de 12,000 BTU",
            Precio = 3500
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(servicio, new ValidationContext(servicio), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "Debe seleccionar una categoría");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Validar_PrecioNoPositivo_RetornaError(double precio)
    {
        // Arrange
        var servicio = new Servicios
        {
            CategoriaServicioId = 1,
            Nombre = "Instalación de aire acondicionado",
            Descripcion = "Instalación de equipo split de 12,000 BTU",
            Precio = precio
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(servicio, new ValidationContext(servicio), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("Precio"));
    }

    [Fact]
    public void Crear_ServicioNuevo_EstaActivo()
    {
        // Arrange
        var servicio = new Servicios();

        // Act
        var activo = servicio.Activo;

        // Assert
        Assert.True(activo);
    }
}
