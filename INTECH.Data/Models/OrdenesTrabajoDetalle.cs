using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class OrdenesTrabajoDetalle
{
    [Key]
    public int DetalleId { get; set; }

    public int OrdenTrabajoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un servicio")]
    public int ServicioId { get; set; }

    [ForeignKey("OrdenTrabajoId")]
    [InverseProperty("OrdenesTrabajoDetalle")]
    public virtual OrdenesTrabajo OrdenTrabajo { get; set; } = null!;

    [ForeignKey("ServicioId")]
    [InverseProperty("OrdenesTrabajoDetalle")]
    public virtual Servicios Servicio { get; set; } = null!;

    [InverseProperty("Detalle")]
    public virtual ICollection<FotosOrdenesTrabajo> FotosOrdenesTrabajo { get; set; } = new List<FotosOrdenesTrabajo>();
}
