namespace INTECH.API.DTOs;

public class ClienteDto
{
    public int ClienteId { get; set; }
    public string? Nombre { get; set; }
    public string? Correo { get; set; }
    public string? RncCedula { get; set; }
    public string? Direccion { get; set; }
    public List<TelefonoClienteDto> TelefonosClientes { get; set; } = new List<TelefonoClienteDto>();
}
