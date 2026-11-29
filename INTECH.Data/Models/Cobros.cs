using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Cobros
{
    [Key]
    public int CobroId { get; set; }

    public bool IsDeleted { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una cotización")]
    public int CotizacionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de comprobante")]
    public int TipoComprobanteId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El monto no puede ser negativo")]
    public double Monto { get; set; }

    public DateTime? FechaFinalizacion { get; set; }

    [ForeignKey("CotizacionId")]
    [InverseProperty("Cobros")]
    public virtual Cotizaciones Cotizacion { get; set; } = null!;

    [ForeignKey("TipoComprobanteId")]
    [InverseProperty("Cobros")]
    public virtual TiposComprobantes TipoComprobante { get; set; } = null!;

    [InverseProperty("Cobro")]
    public virtual ICollection<CobrosDetalle> CobrosDetalle { get; set; } = new List<CobrosDetalle>();
}
