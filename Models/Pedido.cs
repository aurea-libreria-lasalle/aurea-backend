namespace AureaAPi.Models;

public enum MetodoPago{
    TarjetaCredito,
    TarjetaDebito,
    Transferencia    
}

public class Pedido
{
    public int Id{ get; set; }
    public string Nombre{ get; set; } = "";
    public string Folio{ get; set; } = "";
    public int UsuarioId{ get; set; }
    public int DireccionId{ get; set; }
    public DateOnly Fecha{ get; set; }
    public float Subtotal{ get; set; }
    public float CostoEnvio{ get; set; }
    public float Total{ get; set; }
    public MetodoPago MetodoPago{ get; set; }
    public bool Estado{ get; set; }
    
}