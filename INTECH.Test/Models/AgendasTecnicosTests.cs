using INTECH.Models;
using System.ComponentModel.DataAnnotations;

namespace INTECH.Test.Models;

public class AgendasTecnicosTests
{
    [Fact]
    public void Validar_TecnicoAsignado_EsValido()
    {
        // Arrange
        var agendaTecnico = new AgendasTecnicos
        {
            AgendaId = 1,
            TecnicoId = "tecnico-1"
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(agendaTecnico, new ValidationContext(agendaTecnico), errores, true);

        // Assert
        Assert.True(esValido);
    }

    [Fact]
    public void Validar_SinTecnico_RetornaError()
    {
        // Arrange
        var agendaTecnico = new AgendasTecnicos
        {
            AgendaId = 1,
            TecnicoId = ""
        };
        var errores = new List<ValidationResult>();

        // Act
        var esValido = Validator.TryValidateObject(agendaTecnico, new ValidationContext(agendaTecnico), errores, true);

        // Assert
        Assert.False(esValido);
        Assert.Contains(errores, e => e.MemberNames.Contains("TecnicoId"));
    }
}
