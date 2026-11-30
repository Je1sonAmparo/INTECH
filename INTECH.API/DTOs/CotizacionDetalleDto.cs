namespace INTECH.API.DTOs;

public class CotizacionDetalleDto
{
    public int DetalleId { get; set; }
    public int ServicioId { get; set; }
    public int ArticuloId { get; set; }
    public int Cantidad { get; set; }
    public double Precio { get; set; }
}
