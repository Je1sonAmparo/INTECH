namespace INTECH.API.DTOs;

public class LevantamientoDetalleDto
{
    public int DetalleId { get; set; }
    public int ServicioId { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public double DistanciaRecorrido { get; set; }
    public string EspacioDisponible { get; set; } = string.Empty;
    public string DescripcionTecnica { get; set; } = string.Empty;
    public bool Viable { get; set; }
    public List<FotoLevantamientoDto> FotosLevantamientos { get; set; } = new List<FotoLevantamientoDto>();
}
