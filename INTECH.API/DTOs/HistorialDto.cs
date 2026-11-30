namespace INTECH.API.DTOs;

public class HistorialDto
{
    public int HistorialId { get; set; }
    public int SolicitudId { get; set; }
    public int EstadoSolicitudId { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}
