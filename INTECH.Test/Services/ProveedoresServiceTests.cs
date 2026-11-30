using Aplicada1.Core;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Test.Services;

public class ProveedoresServiceTests
{
    [Fact]
    public async Task Guardar_ProveedorNuevo_LoInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var sut = new ProveedoresService(factory);
        var proveedor = new Proveedores
        {
            Nombre = "Eléctrica del Cibao",
            RncCedula = "130987654",
            Correo = "info@electricacibao.com",
            Telefono = "809-244-5566",
            Direccion = "Calle Restauración #20"
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(proveedor);

        // Assert
        Assert.True(resultado.Value);
        await using var contexto = factory.CreateDbContext();
        Assert.Equal(1, await contexto.Proveedores.CountAsync());
    }

    [Fact]
    public async Task Guardar_ProveedorExistente_ModificaElCorreo()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        var sut = new ProveedoresService(factory);
        var proveedor = (await sut.Buscar(proveedorId)).Value;
        Assert.NotNull(proveedor);
        proveedor.Correo = "compras@ochoa.com";

        // Act
        var resultado = (Result<bool>)await sut.Guardar(proveedor);

        // Assert
        Assert.True(resultado.Value);
        var modificado = (await sut.Buscar(proveedorId)).Value;
        Assert.NotNull(modificado);
        Assert.Equal("compras@ochoa.com", modificado.Correo);
    }

    [Theory]
    [InlineData("131456789", 0, true)]
    [InlineData("131456789", 1, false)]
    [InlineData("000000000", 0, false)]
    public async Task ExisteRncCedula_VariosCasos_RetornaLoEsperado(string rncCedula, int proveedorId, bool esperado)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await DatosPrueba.CrearProveedorAsync(factory, "131456789");
        var sut = new ProveedoresService(factory);

        // Act
        var existe = await sut.ExisteRncCedula(rncCedula, proveedorId);

        // Assert
        Assert.Equal(esperado, existe);
    }

    [Fact]
    public async Task Eliminar_ProveedorSinEntradas_LoMarcaComoEliminado()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        var sut = new ProveedoresService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(proveedorId);

        // Assert
        Assert.True(resultado.Value);
        var lista = await sut.GetList(p => true);
        Assert.Empty(lista.Value);
    }

    [Fact]
    public async Task Eliminar_ProveedorConEntradas_NoLoElimina()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        var proveedorId = await DatosPrueba.CrearProveedorAsync(factory);
        await using (var contexto = factory.CreateDbContext())
        {
            contexto.Entradas.Add(new Entradas
            {
                ProveedorId = proveedorId,
                Fecha = DatosPrueba.FechaFija,
                Concepto = "Compra de breakers",
                Total = 900
            });
            await contexto.SaveChangesAsync();
        }
        var sut = new ProveedoresService(factory);

        // Act
        var resultado = (Result<bool>)await sut.Eliminar(proveedorId);

        // Assert
        Assert.False(resultado.Value);
    }
}
