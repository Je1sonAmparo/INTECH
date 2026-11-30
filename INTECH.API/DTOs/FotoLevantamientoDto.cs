namespace INTECH.API.DTOs;

public class FotoLevantamientoDto
{
    public int FotoLevantamientoId { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public string TipoContenido { get; set; } = string.Empty;
    public byte[] Contenido { get; set; } = Array.Empty<byte>();
}
