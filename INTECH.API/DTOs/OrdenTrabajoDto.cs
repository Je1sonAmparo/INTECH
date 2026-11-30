namespace INTECH.API.DTOs;

public class OrdenTrabajoDto
{
    public int OrdenTrabajoId { get; set; }
    public int CotizacionId { get; set; }
    public DateTime? FechaRealizacion { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public string ObservacionesCliente { get; set; } = string.Empty;
    public List<OrdenTrabajoDetalleDto> OrdenesTrabajoDetalle { get; set; } = new List<OrdenTrabajoDetalleDto>();
}
