using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class OrdenesTrabajoTecnicos
{
    [Key]
    public int OrdenTrabajoTecnicoId { get; set; }

    public int OrdenTrabajoId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public string TecnicoId { get; set; } = string.Empty;

    [ForeignKey("OrdenTrabajoId")]
    [InverseProperty("OrdenesTrabajoTecnicos")]
    public virtual OrdenesTrabajo OrdenTrabajo { get; set; } = null!;
}
