using AureaApi.DTOs.Direcciones;
using AureaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureaApi.Controllers;

/// <summary>
/// Controlador REST para gestionar las direcciones de envío del usuario autenticado.
/// </summary>
[ApiController]
[Route("api/direcciones")]
[Authorize]
[Produces("application/json")]
public class DireccionesController : ControllerBase
{
    private readonly IDireccionService _direccionService;

    public DireccionesController(IDireccionService direccionService)
    {
        _direccionService = direccionService;
    }

    /// <summary>
    /// Lista todas las direcciones pertenecientes al usuario autenticado.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<DireccionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<DireccionDto>>> ObtenerTodas(CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var direcciones = await _direccionService.ObtenerPorUsuarioAsync(usuarioId, ct);
        return Ok(direcciones);
    }

    /// <summary>
    /// Obtiene una dirección específica del usuario autenticado.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DireccionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DireccionDto>> ObtenerPorId(int id, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var direccion = await _direccionService.ObtenerPorIdAsync(usuarioId, id, ct);
        if (direccion is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Dirección no encontrada",
                Detail = $"No se encontró la dirección con Id {id}."
            });
        }

        return Ok(direccion);
    }

    /// <summary>
    /// Registra una nueva dirección de envío para el usuario autenticado.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(DireccionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DireccionDto>> Crear([FromBody] CrearDireccionDto dto, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var creada = await _direccionService.CrearAsync(usuarioId, dto, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    /// <summary>
    /// Actualiza una dirección existente si pertenece al usuario autenticado.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DireccionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DireccionDto>> Actualizar(int id, [FromBody] ActualizarDireccionDto dto, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var actualizada = await _direccionService.ActualizarAsync(usuarioId, id, dto, ct);
        return Ok(actualizada);
    }

    /// <summary>
    /// Elimina una dirección si pertenece al usuario autenticado.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        await _direccionService.EliminarAsync(usuarioId, id, ct);
        return NoContent();
    }
}
