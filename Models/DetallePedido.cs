namespace AureaAPi.Models;

public class DetallePedido
{
    public int Id{ get; set; }
    public int PedidoId{ get; set; }
    public int ProductoId{ get; set; }
    public int Cantida{ get; set; }
    public float PrecioUnitario{ get; set; }
    public float Subtotal{ get; set; }
}