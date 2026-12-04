using Microsoft.EntityFrameworkCore;
using INTECH.Models;

namespace INTECH.Context;

public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options)
    {
    }

    public DbSet<EstadosSolicitudes> EstadosSolicitudes { get; set; }
    public DbSet<Solicitudes> Solicitudes { get; set; }
    public DbSet<SolicitudesDetalle> SolicitudesDetalle { get; set; }
    public DbSet<CategoriasServicios> CategoriasServicios { get; set; }
    public DbSet<Servicios> Servicios { get; set; }
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<TelefonosClientes> TelefonosClientes { get; set; }
    public DbSet<Levantamientos> Levantamientos { get; set; }
    public DbSet<LevantamientosDetalle> LevantamientosDetalle { get; set; }
    public DbSet<FotosLevantamientos> FotosLevantamientos { get; set; }
    public DbSet<Agendas> Agendas { get; set; }
    public DbSet<OrdenesTrabajo> OrdenesTrabajo { get; set; }
    public DbSet<AgendasTecnicos> AgendasTecnicos { get; set; }
    public DbSet<OrdenesTrabajoDetalle> OrdenesTrabajoDetalle { get; set; }
    public DbSet<FotosOrdenesTrabajo> FotosOrdenesTrabajo { get; set; }
    public DbSet<TiposComprobantes> TiposComprobantes { get; set; }
    public DbSet<MetodosPago> MetodosPago { get; set; }
    public DbSet<Cobros> Cobros { get; set; }
    public DbSet<CobrosDetalle> CobrosDetalle { get; set; }
    public DbSet<Historiales> Historiales { get; set; }
    public DbSet<Proveedores> Proveedores { get; set; }
    public DbSet<CategoriasArticulos> CategoriasArticulos { get; set; }
    public DbSet<Articulos> Articulos { get; set; }
    public DbSet<Entradas> Entradas { get; set; }
    public DbSet<EntradasDetalle> EntradasDetalle { get; set; }
    public DbSet<Cotizaciones> Cotizaciones { get; set; }
    public DbSet<CotizacionesServicios> CotizacionesServicios { get; set; }
    public DbSet<CotizacionesDetalle> CotizacionesDetalle { get; set; }
    public DbSet<Notificaciones> Notificaciones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EstadosSolicitudes>().HasData(
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 1,
                Nombre = "Pendiente"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 2,
                Nombre = "En proceso"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 3,
                Nombre = "En Espera Administración"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 4,
                Nombre = "En revisión"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 5,
                Nombre = "Enviada al cliente"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 6,
                Nombre = "Aprobada"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 7,
                Nombre = "Rechazada"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 8,
                Nombre = "Pendiente de cobro"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 9,
                Nombre = "Finalizada"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 10,
                Nombre = "Cancelada"
            },
            new EstadosSolicitudes
            {
                EstadoSolicitudId = 11,
                Nombre = "Visita cancelada"
            }
        );

        modelBuilder.Entity<TiposComprobantes>().HasData(
            new TiposComprobantes
            {
                TipoComprobanteId = 1,
                Nombre = "Factura de consumo (B02 / E32)"
            },
            new TiposComprobantes
            {
                TipoComprobanteId = 2,
                Nombre = "Comprobante de Crédito Fiscal (B01 / E31)"
            }
        );

        modelBuilder.Entity<MetodosPago>().HasData(
            new MetodosPago
            {
                MetodoPagoId = 1,
                Nombre = "Efectivo"
            },
            new MetodosPago
            {
                MetodoPagoId = 2,
                Nombre = "Transferencia"
            },
            new MetodosPago
            {
                MetodoPagoId = 3,
                Nombre = "Cheque"
            },
            new MetodosPago
            {
                MetodoPagoId = 4,
                Nombre = "Tarjeta de Crédito"
            }
        );

        modelBuilder.Entity<CategoriasServicios>().HasData(
            new CategoriasServicios
            {
                CategoriaServicioId = 1,
                Nombre = "Instalación"
            },
            new CategoriasServicios
            {
                CategoriaServicioId = 2,
                Nombre = "Mantenimiento"
            }
        );

        modelBuilder.Entity<CategoriasArticulos>().HasData(
            new CategoriasArticulos
            {
                CategoriaArticuloId = 1,
                Nombre = "Cables"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 2,
                Nombre = "Equipos"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 3,
                Nombre = "Tuberías y accesorios"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 4,
                Nombre = "Protección eléctrica"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 5,
                Nombre = "Refrigeración"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 6,
                Nombre = "Lubricantes y combustibles"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 7,
                Nombre = "Limpieza"
            },
            new CategoriasArticulos
            {
                CategoriaArticuloId = 8,
                Nombre = "Insumos"
            }
        );
    }
}
