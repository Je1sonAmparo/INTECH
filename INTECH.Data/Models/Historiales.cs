using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace INTECH.Models;

public class Historiales
{
    [Key]
    public int HistorialId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una solicitud")]
    public int SolicitudId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un estado")]
    public int EstadoSolicitudId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(450)]
    public string UsuarioId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [ForeignKey("SolicitudId")]
    [InverseProperty("Historiales")]
    public virtual Solicitudes Solicitud { get; set; } = null!;

    [ForeignKey("EstadoSolicitudId")]
    [InverseProperty("Historiales")]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public virtual EstadosSolicitudes EstadoSolicitud { get; set; } = null!;
}
