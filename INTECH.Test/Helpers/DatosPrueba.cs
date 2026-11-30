using INTECH.Models;

namespace INTECH.Test.Helpers;

public static class DatosPrueba
{
    public static readonly DateTime FechaFija = new DateTime(2026, 12, 1);

    public static async Task<int> CrearClienteAsync(TestDbContextFactory factory, string rncCedula = "40212345678")
    {
        await using var contexto = factory.CreateDbContext();
        var cliente = new Clientes
        {
            Nombre = "Juan Pérez",
            Correo = "juan@correo.com",
            RncCedula = rncCedula,
            Direccion = "Calle Duarte #10, San Francisco de Macorís"
        };
        contexto.Clientes.Add(cliente);
        await contexto.SaveChangesAsync();
        return cliente.ClienteId;
    }

    public static async Task<int> CrearSolicitudAsync(TestDbContextFactory factory, int clienteId, int estadoSolicitudId = 1)
    {
        await using var contexto = factory.CreateDbContext();
        var solicitud = new Solicitudes
        {
            ClienteId = clienteId,
            Direccion = "Calle Duarte #10, San Francisco de Macorís",
            FechaSolicitud = FechaFija,
            EstadoSolicitudId = estadoSolicitudId
        };
        contexto.Solicitudes.Add(solicitud);
        await contexto.SaveChangesAsync();
        return solicitud.SolicitudId;
    }

    public static async Task<int> CrearServicioAsync(TestDbContextFactory factory, string nombre = "Instalación de aire acondicionado")
    {
        await using var contexto = factory.CreateDbContext();
        var servicio = new Servicios
        {
            CategoriaServicioId = 1,
            Nombre = nombre,
            Descripcion = "Instalación de equipo split de 12,000 BTU",
            Precio = 3500
        };
        contexto.Servicios.Add(servicio);
        await contexto.SaveChangesAsync();
        return servicio.ServicioId;
    }

    public static async Task<int> CrearArticuloAsync(TestDbContextFactory factory, int existencia = 10, string nombre = "Cable THHN #12")
    {
        await using var contexto = factory.CreateDbContext();
        var articulo = new Articulos
        {
            CategoriaArticuloId = 1,
            Nombre = nombre,
            Descripcion = "Rollo de cable de cobre",
            Marca = "Phelps Dodge",
            Existencia = existencia,
            Precio = 150
        };
        contexto.Articulos.Add(articulo);
        await contexto.SaveChangesAsync();
        return articulo.ArticuloId;
    }

    public static async Task<int> CrearProveedorAsync(TestDbContextFactory factory, string rncCedula = "131456789")
    {
        await using var contexto = factory.CreateDbContext();
        var proveedor = new Proveedores
        {
            Nombre = "Ferretería Ochoa",
            RncCedula = rncCedula,
            Correo = "ventas@ochoa.com",
            Telefono = "809-588-1234",
            Direccion = "Av. Libertad #45"
        };
        contexto.Proveedores.Add(proveedor);
        await contexto.SaveChangesAsync();
        return proveedor.ProveedorId;
    }

    public static async Task<int> CrearCotizacionAsync(TestDbContextFactory factory, int solicitudId)
    {
        await using var contexto = factory.CreateDbContext();
        var cotizacion = new Cotizaciones
        {
            SolicitudId = solicitudId,
            Fecha = FechaFija,
            Total = 4130
        };
        contexto.Cotizaciones.Add(cotizacion);
        await contexto.SaveChangesAsync();
        return cotizacion.CotizacionId;
    }

    public static async Task<int> CrearOrdenTrabajoAsync(TestDbContextFactory factory, int cotizacionId, DateTime? fechaRealizacion = null)
    {
        await using var contexto = factory.CreateDbContext();
        var orden = new OrdenesTrabajo
        {
            CotizacionId = cotizacionId,
            FechaRealizacion = fechaRealizacion
        };
        contexto.OrdenesTrabajo.Add(orden);
        await contexto.SaveChangesAsync();
        return orden.OrdenTrabajoId;
    }
}
