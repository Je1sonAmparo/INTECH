namespace INTECH.API.DTOs;

public class LevantamientoDto
{
    public int LevantamientoId { get; set; }
    public int SolicitudId { get; set; }
    public int TensionMedida { get; set; }
    public int BreakerPrincipal { get; set; }
    public int ConsumoMensual { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public bool EsBorrador { get; set; }
    public List<LevantamientoDetalleDto> LevantamientosDetalle { get; set; } = new List<LevantamientoDetalleDto>();
}
