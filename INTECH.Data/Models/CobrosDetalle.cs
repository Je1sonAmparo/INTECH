using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class CobrosDetalle
{
    [Key]
    public int DetalleId { get; set; }

    public int CobroId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un método de pago")]
    public int MetodoPagoId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor que cero")]
    public double Monto { get; set; }

    [ForeignKey("CobroId")]
    [InverseProperty("CobrosDetalle")]
    public virtual Cobros Cobro { get; set; } = null!;

    [ForeignKey("MetodoPagoId")]
    [InverseProperty("CobrosDetalle")]
    public virtual MetodosPago MetodoPago { get; set; } = null!;
}
