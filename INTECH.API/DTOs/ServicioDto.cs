namespace INTECH.API.DTOs;

public class ServicioDto
{
    public int ServicioId { get; set; }
    public int CategoriaServicioId { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public double Precio { get; set; }
    public bool Activo { get; set; }
}
