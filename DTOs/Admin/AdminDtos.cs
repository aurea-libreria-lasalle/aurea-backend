using System.ComponentModel.DataAnnotations;
using AureaApi.DTOs.Productos;

namespace AureaApi.DTOs.Admin;

/// <summary>
/// Datos de entrada para cambiar el estado de un pedido desde administración.
/// </summary>
public class CambiarEstadoPedidoDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Pendiente|Pagado|Enviado|Entregado|Cancelado)$",
        ErrorMessage = "El estado debe ser Pendiente, Pagado, Enviado, Entregado o Cancelado.")]
    public string Estado { get; set; } = string.Empty;
}

/// <summary>
/// Resumen operativo para el panel de administración.
/// </summary>
public class AdminResumenDto
{
    public int TotalPedidos { get; set; }
    public decimal VentasTotales { get; set; }
    public int ProductosStockBajo { get; set; }
    public List<ProductoDto> ListaStockBajo { get; set; } = [];
}
