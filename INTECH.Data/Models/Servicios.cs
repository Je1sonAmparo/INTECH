using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Servicios
{
    [Key]
    public int ServicioId { get; set; }

    public bool IsDeleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría")]
    public int CategoriaServicioId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que cero")]
    public double Precio { get; set; }

    public bool Activo { get; set; } = true;

    [ForeignKey("CategoriaServicioId")]
    [InverseProperty("Servicios")]
    public virtual CategoriasServicios CategoriaServicio { get; set; } = null!;

    [InverseProperty("Servicio")]
    public virtual ICollection<SolicitudesDetalle> SolicitudesDetalle { get; set; } = new List<SolicitudesDetalle>();

    [InverseProperty("Servicio")]
    public virtual ICollection<LevantamientosDetalle> LevantamientosDetalle { get; set; } = new List<LevantamientosDetalle>();

    [InverseProperty("Servicio")]
    public virtual ICollection<CotizacionesServicios> CotizacionesServicios { get; set; } = new List<CotizacionesServicios>();

    [InverseProperty("Servicio")]
    public virtual ICollection<CotizacionesDetalle> CotizacionesDetalle { get; set; } = new List<CotizacionesDetalle>();

    [InverseProperty("Servicio")]
    public virtual ICollection<OrdenesTrabajoDetalle> OrdenesTrabajoDetalle { get; set; } = new List<OrdenesTrabajoDetalle>();
}
