using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Entradas
{
    [Key]
    public int EntradaId { get; set; }

    public bool IsDeleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un proveedor")]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "Debe ingresar la fecha de entrada")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Debe ingresar un concepto")]
    [StringLength(250, ErrorMessage = "El concepto no puede superar los 250 caracteres")]
    public string Concepto { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor que cero")]
    public double Total { get; set; }

    [ForeignKey("ProveedorId")]
    [InverseProperty("Entradas")]
    public virtual Proveedores Proveedor { get; set; } = null!;

    [InverseProperty("Entrada")]
    public virtual ICollection<EntradasDetalle> EntradasDetalle { get; set; } = new List<EntradasDetalle>();
}
