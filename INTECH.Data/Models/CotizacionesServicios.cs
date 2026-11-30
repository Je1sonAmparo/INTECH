using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class CotizacionesServicios
{
    [Key]
    public int DetalleId { get; set; }

    public int CotizacionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un servicio")]
    public int ServicioId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo")]
    public double Precio { get; set; }

    [ForeignKey("CotizacionId")]
    [InverseProperty("CotizacionesServicios")]
    public virtual Cotizaciones Cotizacion { get; set; } = null!;

    [ForeignKey("ServicioId")]
    [InverseProperty("CotizacionesServicios")]
    public virtual Servicios Servicio { get; set; } = null!;
}
