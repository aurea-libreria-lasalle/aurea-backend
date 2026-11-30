namespace AureaApi.Models;

// Se guarda como texto en la base (HasConversion<string>) para que el JSON diga "Pendiente" y no 0
public enum EstadoPedido
{
    Pendiente,
    Pagado,
    Enviado,
    Entregado,
    Cancelado
}
