using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Articulos
{
    [Key]
    public int ArticuloId { get; set; }

    public bool IsDeleted { get; set; }

    public int CategoriaArticuloId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar los 200 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "La existencia no puede ser negativa")]
    public int Existencia { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que cero")]
    public double Precio { get; set; }

    [ForeignKey("CategoriaArticuloId")]
    [InverseProperty("Articulos")]
    public virtual CategoriasArticulos CategoriaArticulo { get; set; } = null!;

    [InverseProperty("Articulo")]
    public virtual ICollection<EntradasDetalle> EntradasDetalle { get; set; } = new List<EntradasDetalle>();

    [InverseProperty("Articulo")]
    public virtual ICollection<CotizacionesDetalle> CotizacionesDetalle { get; set; } = new List<CotizacionesDetalle>();
}
