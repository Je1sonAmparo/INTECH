namespace INTECH.API.DTOs;

public class CotizacionDto
{
    public int CotizacionId { get; set; }
    public int SolicitudId { get; set; }
    public DateTime Fecha { get; set; }
    public double PorcentajeItbis { get; set; }
    public double Total { get; set; }
    public DateTime? FechaEnvio { get; set; }
    public DateTime? FechaRespuesta { get; set; }
    public string MotivoRechazo { get; set; } = string.Empty;
    public List<CotizacionServicioDto> CotizacionesServicios { get; set; } = new List<CotizacionServicioDto>();
    public List<CotizacionDetalleDto> CotizacionesDetalle { get; set; } = new List<CotizacionDetalleDto>();
}
