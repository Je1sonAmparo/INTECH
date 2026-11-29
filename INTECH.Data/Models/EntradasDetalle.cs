using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class EntradasDetalle
{
    [Key]
    public int DetalleId { get; set; }

    public int EntradaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un artículo")]
    public int ArticuloId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero")]
    public int Cantidad { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El costo debe ser mayor que cero")]
    public double Costo { get; set; }

    [ForeignKey("EntradaId")]
    [InverseProperty("EntradasDetalle")]
    public virtual Entradas Entrada { get; set; } = null!;

    [ForeignKey("ArticuloId")]
    [InverseProperty("EntradasDetalle")]
    public virtual Articulos Articulo { get; set; } = null!;
}
