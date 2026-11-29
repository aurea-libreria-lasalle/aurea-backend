using AureaApi.DTOs.Carrito;
using AureaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureaApi.Controllers;

/// <summary>
/// Controlador REST para el carrito de compras persistente del usuario autenticado.
/// </summary>
[ApiController]
[Route("api/carrito")]
[Authorize]
[Produces("application/json")]
public class CarritoController : ControllerBase
{
    private readonly ICarritoService _carritoService;

    public CarritoController(ICarritoService carritoService)
    {
        _carritoService = carritoService;
    }

    /// <summary>
    /// Obtiene el carrito actual del usuario con subtotal, envío y total calculados en servidor.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CarritoDto>> ObtenerCarrito(CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var carrito = await _carritoService.ObtenerCarritoAsync(usuarioId, ct);
        return Ok(carrito);
    }

    /// <summary>
    /// Agrega un libro al carrito o suma su cantidad si ya estaba agregado.
    /// </summary>
    [HttpPost("items")]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarritoDto>> AgregarItem([FromBody] AgregarCarritoItemDto dto, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var carrito = await _carritoService.AgregarItemAsync(usuarioId, dto, ct);
        return StatusCode(StatusCodes.Status201Created, carrito);
    }

    /// <summary>
    /// Actualiza la cantidad de un renglón del carrito respetando el stock disponible.
    /// </summary>
    [HttpPut("items/{id:int}")]
    [ProducesResponseType(typeof(CarritoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarritoDto>> ActualizarCantidad(
        int id,
        [FromBody] ActualizarCarritoItemDto dto,
        CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var carrito = await _carritoService.ActualizarCantidadItemAsync(usuarioId, id, dto, ct);
        return Ok(carrito);
    }

    /// <summary>
    /// Elimina un renglón del carrito del usuario autenticado.
    /// </summary>
    [HttpDelete("items/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarItem(int id, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        await _carritoService.EliminarItemAsync(usuarioId, id, ct);
        return NoContent();
    }

    /// <summary>
    /// Vacía todos los renglones del carrito del usuario autenticado.
    /// </summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> VaciarCarrito(CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        await _carritoService.VaciarCarritoAsync(usuarioId, ct);
        return NoContent();
    }
}
