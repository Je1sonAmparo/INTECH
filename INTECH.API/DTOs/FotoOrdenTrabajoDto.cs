namespace INTECH.API.DTOs;

public class FotoOrdenTrabajoDto
{
    public int FotoOrdenTrabajoId { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public string TipoContenido { get; set; } = string.Empty;
    public byte[] Contenido { get; set; } = Array.Empty<byte>();
}
