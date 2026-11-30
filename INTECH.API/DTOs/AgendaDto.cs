namespace INTECH.API.DTOs;

public class AgendaDto
{
    public int AgendaId { get; set; }
    public int? SolicitudId { get; set; }
    public int? OrdenTrabajoId { get; set; }
    public DateTime Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public List<AgendaTecnicoDto> AgendasTecnicos { get; set; } = new List<AgendaTecnicoDto>();
}
