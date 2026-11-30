namespace AureaApi.Models;

public class Pedido
{
    public int Id{ get; set; }
    public string Folio{ get; set; } = "";
    public int UsuarioId{ get; set; }
    public int DireccionId{ get; set; }
    public DateTime Fecha{ get; set; }
    public decimal Subtotal{ get; set; }
    public decimal CostoEnvio{ get; set; }
    public decimal Total{ get; set; }
    public MetodoPago MetodoPago{ get; set; }
    public EstadoPedido Estado{ get; set; } = EstadoPedido.Pendiente;
}
