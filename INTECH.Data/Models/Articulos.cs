using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Articulos
{
    [Key]
    public int ArticuloId { get; set; }

    public bool IsDeleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría")]
    public int CategoriaArticuloId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar los 200 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "La marca no puede superar los 80 caracteres")]
    public string Marca { get; set; } = string.Empty;

    public byte[] Foto { get; set; } = Array.Empty<byte>();

    [StringLength(100)]
    public string FotoTipo { get; set; } = string.Empty;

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
