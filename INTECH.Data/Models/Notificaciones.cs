using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class Notificaciones
{
    [Key]
    public int NotificacionId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public string UsuarioId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(300, ErrorMessage = "El mensaje no puede superar los 300 caracteres")]
    public string Mensaje { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public string Url { get; set; } = string.Empty;

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    public bool Leida { get; set; }
}
