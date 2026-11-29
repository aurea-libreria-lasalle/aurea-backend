namespace AureaApi.Models;

public class Carrito
{
    public int Id{ get; set; }
    public int UsuarioId{ get; set; }
    public DateOnly FechaActualizacion{ get; set; }
}