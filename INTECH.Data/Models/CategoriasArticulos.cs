using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INTECH.Models;

public class CategoriasArticulos
{
    [Key]
    public int CategoriaArticuloId { get; set; }

    [Required(ErrorMessage = "Este Campo Es Requerido")]
    [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [InverseProperty("CategoriaArticulo")]
    public virtual ICollection<Articulos> Articulos { get; set; } = new List<Articulos>();
}
