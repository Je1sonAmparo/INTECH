namespace INTECH.API.DTOs;

public class CobroDto
{
    public int CobroId { get; set; }
    public DateTime Fecha { get; set; }
    public int CotizacionId { get; set; }
    public int TipoComprobanteId { get; set; }
    public double Monto { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
    public List<CobroDetalleDto> CobrosDetalle { get; set; } = new List<CobroDetalleDto>();
}
