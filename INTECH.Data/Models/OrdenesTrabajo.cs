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

    public DateTime? FechaRealizacion { get; set; }

    public string Observaciones { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Las observaciones del cliente no pueden superar los 1000 caracteres")]
    public string ObservacionesCliente { get; set; } = string.Empty;

    [ForeignKey("CotizacionId")]
    [InverseProperty("OrdenesTrabajo")]
    public virtual Cotizaciones Cotizacion { get; set; } = null!;

    [InverseProperty("OrdenTrabajo")]
    public virtual ICollection<Agendas> Agendas { get; set; } = new List<Agendas>();

    [InverseProperty("OrdenTrabajo")]
    public virtual ICollection<OrdenesTrabajoDetalle> OrdenesTrabajoDetalle { get; set; } = new List<OrdenesTrabajoDetalle>();
}
