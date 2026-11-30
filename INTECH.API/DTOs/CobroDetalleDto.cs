namespace INTECH.API.DTOs;

public class CobroDetalleDto
{
    public int DetalleId { get; set; }
    public DateTime Fecha { get; set; }
    public int MetodoPagoId { get; set; }
    public double Monto { get; set; }
}
