using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class OrdenesTrabajo
{
    [Key]
    public int OrdenTrabajoId { get; set; }

    public bool IsDeleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una cotización")]
    public int CotizacionId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public TimeOnly HoraInicio { get; set; } = new TimeOnly(8, 0);

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public TimeOnly HoraFin { get; set; } = new TimeOnly(12, 0);

    public DateTime? FechaRealizacion { get; set; }

    public string Observaciones { get; set; } = string.Empty;

    [ForeignKey("CotizacionId")]
    [InverseProperty("OrdenesTrabajo")]
    public virtual Cotizaciones Cotizacion { get; set; } = null!;

    [InverseProperty("OrdenTrabajo")]
    public virtual ICollection<OrdenesTrabajoTecnicos> OrdenesTrabajoTecnicos { get; set; } = new List<OrdenesTrabajoTecnicos>();

    [InverseProperty("OrdenTrabajo")]
    public virtual ICollection<OrdenesTrabajoDetalle> OrdenesTrabajoDetalle { get; set; } = new List<OrdenesTrabajoDetalle>();
}
