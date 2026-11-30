using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class ArticulosTests
{
    [Fact]
    public void Validar_ArticuloCompleto_EsValido()
    {
        // Arrange
        var articulo = new Articulos
        {
            CategoriaArticuloId = 1,
            Nombre = "Cable THHN #12",
            Descripcion = "Rollo de cable de cobre",
            Marca = "Phelps Dodge",
            Existencia = 10,
            Precio = 150
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(articulo, new ValidationContext(articulo), errores, true);

        // Assert
        Assert.True(esValido);
        Assert.Empty(errores);
    }

    [Fact]
    public void Validar_ExistenciaNegativa_RetornaError()
    {
        // Arrange
        var articulo = new Articulos
        {
            CategoriaArticuloId = 1,
            Nombre = "Cable THHN #12",
            Descripcion = "Rollo de cable de cobre",
            Existencia = -1,
            Precio = 150
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(articulo, new ValidationContext(articulo), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.ErrorMessage == "La existencia no puede ser negativa");
    }

    [Theory]
    [InlineData(0.01, true)]
    [InlineData(0, false)]
    [InlineData(-5, false)]
    public void Validar_Precio_DebeSerMayorQueCero(double precio, bool esperado)
    {
        // Arrange
        var articulo = new Articulos
        {
            CategoriaArticuloId = 1,
            Nombre = "Cable THHN #12",
            Descripcion = "Rollo de cable de cobre",
            Existencia = 10,
            Precio = precio
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(articulo, new ValidationContext(articulo), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Theory]
    [InlineData(80, true)]
    [InlineData(81, false)]
    public void Validar_LargoDeLaMarca_RespetaElLimite(int largo, bool esperado)
    {
        // Arrange
        var articulo = new Articulos
        {
            CategoriaArticuloId = 1,
            Nombre = "Cable THHN #12",
            Descripcion = "Rollo de cable de cobre",
            Marca = new string('M', largo),
            Existencia = 10,
            Precio = 150
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(articulo, new ValidationContext(articulo), errores, true);

        // Assert
        Assert.Equal(esperado, esValido);
    }

    [Fact]
    public void Validar_SinCategoria_RetornaError()
    {
        // Arrange
        var articulo = new Articulos
        {
            CategoriaArticuloId = 0,
            Nombre = "Cable THHN #12",
            Descripcion = "Rollo de cable de cobre",
            Existencia = 10,
            Precio = 150
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(articulo, new ValidationContext(articulo), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("CategoriaArticuloId"));
    }
}
