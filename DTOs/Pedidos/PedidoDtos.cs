using System.ComponentModel.DataAnnotations;

namespace AureaApi.DTOs.Pedidos;

/// <summary>
/// Datos de entrada para confirmar un pedido (checkout).
/// </summary>
public class CrearPedidoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una dirección de envío válida.")]
    public int DireccionId { get; set; }

    [Required(ErrorMessage = "El método de pago es obligatorio.")]
    [RegularExpression("^(Tarjeta|Transferencia|ContraEntrega)$",
        ErrorMessage = "El método de pago debe ser Tarjeta, Transferencia o ContraEntrega.")]
    public string MetodoPago { get; set; } = string.Empty;
}

/// <summary>
/// Renglón de detalle de un pedido con precio congelado al momento de compra.
/// </summary>
public class DetallePedidoDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

/// <summary>
/// Representación completa de un pedido.
/// </summary>
public class PedidoDto
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public int DireccionId { get; set; }
    public List<DetallePedidoDto> Detalles { get; set; } = [];
}
