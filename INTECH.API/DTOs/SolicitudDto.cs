namespace INTECH.API.DTOs;

public class SolicitudDto
{
    public int SolicitudId { get; set; }
    public int ClienteId { get; set; }
    public string Direccion { get; set; } = string.Empty;
    public string ObservacionesCliente { get; set; } = string.Empty;
    public DateTime FechaSolicitud { get; set; }
    public int EstadoSolicitudId { get; set; }
    public List<SolicitudDetalleDto> SolicitudesDetalle { get; set; } = new List<SolicitudDetalleDto>();
}
