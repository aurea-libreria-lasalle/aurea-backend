using AureaApi.DTOs.Pedidos;
using AureaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureaApi.Controllers;

/// <summary>
/// Controlador REST para que el cliente consulte, cree y cancele sus propios pedidos.
/// </summary>
[ApiController]
[Route("api/pedidos")]
[Authorize]
[Produces("application/json")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    /// <summary>
    /// Lista los pedidos pertenecientes al usuario autenticado.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<PedidoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<PedidoDto>>> ObtenerMisPedidos(CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var pedidos = await _pedidoService.ObtenerPorUsuarioAsync(usuarioId, ct);
        return Ok(pedidos);
    }

    /// <summary>
    /// Obtiene el detalle de un pedido si pertenece al usuario autenticado.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var pedido = await _pedidoService.ObtenerPorIdAsync(usuarioId, id, ct);
        if (pedido is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Pedido no encontrado",
                Detail = $"No se encontró el pedido con Id {id}."
            });
        }

        return Ok(pedido);
    }

    /// <summary>
    /// Confirma la compra (checkout) creando el pedido a partir del carrito actual del usuario.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoDto>> Crear([FromBody] CrearPedidoDto dto, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var pedido = await _pedidoService.CrearPedidoAsync(usuarioId, dto, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, pedido);
    }

    /// <summary>
    /// Cancela un pedido en estado Pendiente perteneciente al usuario autenticado.
    /// </summary>
    [HttpPut("{id:int}/cancelar")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoDto>> Cancelar(int id, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var pedido = await _pedidoService.CancelarPorUsuarioAsync(usuarioId, id, ct);
        return Ok(pedido);
    }
}
