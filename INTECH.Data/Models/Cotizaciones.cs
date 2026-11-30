using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Cotizaciones
{
    [Key]
    public int CotizacionId { get; set; }

    public bool IsDeleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una solicitud")]
    public int SolicitudId { get; set; }

    [Required(ErrorMessage = "Debe ingresar la fecha")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    public double PorcentajeItbis { get; set; } = 18;

    [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor que cero")]
    public double Total { get; set; }

    public DateTime? FechaEnvio { get; set; }

    public DateTime? FechaRespuesta { get; set; }

    [StringLength(1000, ErrorMessage = "El motivo no puede superar los 1000 caracteres")]
    public string MotivoRechazo { get; set; } = string.Empty;

    [ForeignKey("SolicitudId")]
    [InverseProperty("Cotizaciones")]
    public virtual Solicitudes Solicitud { get; set; } = null!;

    [InverseProperty("Cotizacion")]
    public virtual ICollection<CotizacionesServicios> CotizacionesServicios { get; set; } = new List<CotizacionesServicios>();

    [InverseProperty("Cotizacion")]
    public virtual ICollection<CotizacionesDetalle> CotizacionesDetalle { get; set; } = new List<CotizacionesDetalle>();

    [InverseProperty("Cotizacion")]
    public virtual ICollection<OrdenesTrabajo> OrdenesTrabajo { get; set; } = new List<OrdenesTrabajo>();

    [InverseProperty("Cotizacion")]
    public virtual ICollection<Cobros> Cobros { get; set; } = new List<Cobros>();
}
