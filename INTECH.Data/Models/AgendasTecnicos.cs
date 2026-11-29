using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class AgendasTecnicos
{
    [Key]
    public int AgendaTecnicoId { get; set; }

    public int AgendaId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    public string TecnicoId { get; set; } = string.Empty;

    [ForeignKey("AgendaId")]
    [InverseProperty("AgendasTecnicos")]
    public virtual Agendas Agenda { get; set; } = null!;
}
