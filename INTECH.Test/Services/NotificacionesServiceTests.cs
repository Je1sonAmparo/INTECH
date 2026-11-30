using Aplicada1.Core;
using INTECH.Data;
using INTECH.Models;
using INTECH.Services;
using INTECH.Test.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace INTECH.Test.Services;

public class NotificacionesServiceTests
{
    private static async Task<ServiceProvider> CrearProveedorAsync(SqliteConnection conexion)
    {
        var servicios = new ServiceCollection();
        servicios.AddLogging();
        servicios.AddSignalR();
        servicios.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(conexion));
        servicios.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        var proveedor = servicios.BuildServiceProvider();
        var contexto = proveedor.GetRequiredService<ApplicationDbContext>();
        await contexto.Database.EnsureCreatedAsync();
        return proveedor;
    }

    private static NotificacionesService CrearServicio(TestDbContextFactory factory, ServiceProvider proveedor)
    {
        return new NotificacionesService(
            factory,
            proveedor.GetRequiredService<IHubContext<NotificacionesHub>>(),
            proveedor.GetRequiredService<UserManager<ApplicationUser>>());
    }

    [Fact]
    public async Task Guardar_NotificacionNueva_LaInserta()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var sut = CrearServicio(factory, proveedor);
        var notificacion = new Notificaciones
        {
            UsuarioId = "usuario-1",
            Mensaje = "Tiene una nueva solicitud",
            Url = "/Gerente/Solicitud/Index",
            Fecha = DatosPrueba.FechaFija
        };

        // Act
        var resultado = (Result<bool>)await sut.Guardar(notificacion);

        // Assert
        Assert.True(resultado.Value);
        var guardada = (await sut.Buscar(notificacion.NotificacionId)).Value;
        Assert.NotNull(guardada);
        Assert.False(guardada.Leida);
    }

    [Fact]
    public async Task MarcarTodasLeidas_UsuarioConPendientes_LasMarcaSoloAEl()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var sut = CrearServicio(factory, proveedor);
        await sut.Guardar(new Notificaciones { UsuarioId = "usuario-1", Mensaje = "Primera", Url = "/", Fecha = DatosPrueba.FechaFija });
        await sut.Guardar(new Notificaciones { UsuarioId = "usuario-1", Mensaje = "Segunda", Url = "/", Fecha = DatosPrueba.FechaFija });
        await sut.Guardar(new Notificaciones { UsuarioId = "usuario-2", Mensaje = "Otra", Url = "/", Fecha = DatosPrueba.FechaFija });

        // Act
        var resultado = (Result<bool>)await sut.MarcarTodasLeidas("usuario-1");

        // Assert
        Assert.True(resultado.Value);
        var pendientes = await sut.GetList(n => !n.Leida);
        var pendiente = Assert.Single(pendientes.Value);
        Assert.Equal("usuario-2", pendiente.UsuarioId);
    }

    [Fact]
    public async Task EnviarAUsuarios_ListaVacia_RetornaFalse()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var sut = CrearServicio(factory, proveedor);

        // Act
        var resultado = (Result<bool>)await sut.EnviarAUsuarios(new List<string>(), "Mensaje", "/");

        // Assert
        Assert.False(resultado.Value);
    }

    [Fact]
    public async Task EnviarAUsuarios_UsuariosRepetidos_CreaUnaNotificacionPorUsuario()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var sut = CrearServicio(factory, proveedor);
        var usuarios = new List<string> { "usuario-1", "usuario-2", "usuario-1" };

        // Act
        var resultado = (Result<bool>)await sut.EnviarAUsuarios(usuarios, "Agenda asignada", "/Tecnico/Agenda/Index");

        // Assert
        Assert.True(resultado.Value);
        var lista = await sut.GetList(n => true);
        Assert.Equal(2, lista.Value.Count);
    }

    [Fact]
    public async Task EnviarARol_TecnicosActivos_NotificaSoloALosActivos()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var userManager = proveedor.GetRequiredService<UserManager<ApplicationUser>>();
        var activo = new ApplicationUser { UserName = "luis" };
        var inactivo = new ApplicationUser { UserName = "pedro", Inactivo = true };
        await userManager.CreateAsync(activo);
        await userManager.CreateAsync(inactivo);
        await userManager.AddToRoleAsync(activo, "Técnico");
        await userManager.AddToRoleAsync(inactivo, "Técnico");
        var sut = CrearServicio(factory, proveedor);

        // Act
        var resultado = (Result<bool>)await sut.EnviarARol("Técnico", "Nueva orden de trabajo", "/Tecnico/Orden/Index");

        // Assert
        Assert.True(resultado.Value);
        var lista = await sut.GetList(n => true);
        var notificacion = Assert.Single(lista.Value);
        Assert.Equal(activo.Id, notificacion.UsuarioId);
    }

    [Theory]
    [InlineData("Juan", "Juan")]
    [InlineData("Juan Pérez", "Juan Pérez")]
    [InlineData("Juan Carlos Pérez", "Juan Carlos")]
    [InlineData("Juan Carlos Pérez Gómez", "Juan Pérez")]
    public async Task NombreCorto_VariasCantidadesDeNombres_RetornaElNombreCorto(string nombre, string esperado)
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var sut = CrearServicio(factory, proveedor);

        // Act
        var resultado = sut.NombreCorto(nombre);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public async Task DescribirHorario_FechaYHoras_RetornaElTextoEnEspanol()
    {
        // Arrange
        await using var factory = await TestDbContextFactory.CreateAsync();
        await using var conexion = new SqliteConnection("Data Source=:memory:");
        await conexion.OpenAsync();
        await using var proveedor = await CrearProveedorAsync(conexion);
        var sut = CrearServicio(factory, proveedor);

        // Act
        var resultado = sut.DescribirHorario(new DateTime(2026, 12, 1), new TimeOnly(9, 0), new TimeOnly(11, 0));

        // Assert
        Assert.StartsWith("el martes 1 de diciembre, de 9:00", resultado);
        Assert.Contains(" a 11:00", resultado);
    }
}
