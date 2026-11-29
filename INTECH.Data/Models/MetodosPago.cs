using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class MetodosPago
{
    [Key]
    public int MetodoPagoId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [InverseProperty("MetodoPago")]
    public virtual ICollection<CobrosDetalle> CobrosDetalle { get; set; } = new List<CobrosDetalle>();
}
