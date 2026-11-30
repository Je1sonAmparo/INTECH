namespace INTECH.API.DTOs;

public class ArticuloDto
{
    public int ArticuloId { get; set; }
    public int CategoriaArticuloId { get; set; }
    public string? Nombre { get; set; }
    public int Existencia { get; set; }
    public double Precio { get; set; }
}
