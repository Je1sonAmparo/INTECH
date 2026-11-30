namespace INTECH.API.DTOs;

public class EntradaDto
{
    public int EntradaId { get; set; }
    public int ProveedorId { get; set; }
    public DateTime Fecha { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public double Total { get; set; }
    public List<EntradaDetalleDto> EntradasDetalle { get; set; } = new List<EntradaDetalleDto>();
}
