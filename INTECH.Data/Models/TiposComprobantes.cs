using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class TiposComprobantes
{
    [Key]
    public int TipoComprobanteId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [InverseProperty("TipoComprobante")]
    public virtual ICollection<Cobros> Cobros { get; set; } = new List<Cobros>();
}
