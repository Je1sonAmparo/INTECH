namespace INTECH.API.DTOs;

public class OrdenTrabajoDetalleDto
{
    public int DetalleId { get; set; }
    public int ServicioId { get; set; }
    public List<FotoOrdenTrabajoDto> FotosOrdenesTrabajo { get; set; } = new List<FotoOrdenTrabajoDto>();
}
