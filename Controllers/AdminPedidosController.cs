using AureaApi.DTOs.Admin;
using AureaApi.DTOs.Pedidos;
using AureaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureaApi.Controllers;

/// <summary>
/// Controlador REST del panel de administración para gestión de pedidos y resumen operativo.
/// </summary>
[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
[Produces("application/json")]
public class AdminPedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly IProductoService _productoService;

    public AdminPedidosController(IPedidoService pedidoService, IProductoService productoService)
    {
        _pedidoService = pedidoService;
        _productoService = productoService;
    }

    /// <summary>
    /// Lista todos los pedidos de la tienda, con filtro opcional por estado.
    /// </summary>
    [HttpGet("pedidos")]
    [ProducesResponseType(typeof(List<PedidoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<PedidoDto>>> ObtenerPedidos([FromQuery] string? estado, CancellationToken ct)
    {
        var pedidos = await _pedidoService.ObtenerTodosAdminAsync(estado, ct);
        return Ok(pedidos);
    }

    /// <summary>
    /// Cambia el estado de un pedido siguiendo las transiciones permitidas.
    /// </summary>
    [HttpPut("pedidos/{id:int}/estado")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoDto>> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoPedidoDto dto,
        CancellationToken ct)
    {
        var pedido = await _pedidoService.CambiarEstadoAdminAsync(id, dto, ct);
        return Ok(pedido);
    }

    /// <summary>
    /// Devuelve los totales de pedidos, ventas y libros con stock bajo (<= 5).
    /// </summary>
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(AdminResumenDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AdminResumenDto>> ObtenerResumen(CancellationToken ct)
    {
        var pedidos = await _pedidoService.ObtenerTodosAdminAsync(null, ct);
        var stockBajo = await _productoService.ObtenerStockBajoAsync(5, ct);

        var resumen = new AdminResumenDto
        {
            TotalPedidos = pedidos.Count,
            VentasTotales = pedidos.Where(p => p.Estado != "Cancelado").Sum(p => p.Total),
            ProductosStockBajo = stockBajo.Count,
            ListaStockBajo = stockBajo
        };

        return Ok(resumen);
    }
}
