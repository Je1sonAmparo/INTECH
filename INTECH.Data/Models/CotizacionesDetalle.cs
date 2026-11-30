using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class CotizacionesDetalle
{
    [Key]
    public int DetalleId { get; set; }

    public int CotizacionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un servicio")]
    public int ServicioId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un artículo")]
    public int ArticuloId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero")]
    public int Cantidad { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo")]
    public double Precio { get; set; }

    [ForeignKey("CotizacionId")]
    [InverseProperty("CotizacionesDetalle")]
    public virtual Cotizaciones Cotizacion { get; set; } = null!;

    [ForeignKey("ServicioId")]
    [InverseProperty("CotizacionesDetalle")]
    public virtual Servicios Servicio { get; set; } = null!;

    [ForeignKey("ArticuloId")]
    [InverseProperty("CotizacionesDetalle")]
    public virtual Articulos Articulo { get; set; } = null!;
}
