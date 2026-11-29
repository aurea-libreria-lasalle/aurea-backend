using AureaApi.DTOs.Auth;
using AureaApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AureaApi.Controllers;

/// <summary>
/// Controlador REST para registro, autenticación JWT y gestión del perfil del usuario.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registra una nueva cuenta con rol Cliente.
    /// </summary>
    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Registrar([FromBody] RegistroDto dto, CancellationToken ct)
    {
        var usuario = await _authService.RegistrarAsync(dto, ct);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    /// <summary>
    /// Inicia sesión y devuelve el token JWT junto con los datos del usuario.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginRespuestaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginRespuestaDto>> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var respuesta = await _authService.LoginAsync(dto, ct);
        return Ok(respuesta);
    }

    /// <summary>
    /// Obtiene el perfil del usuario autenticado.
    /// </summary>
    [HttpGet("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> ObtenerPerfil(CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var perfil = await _authService.ObtenerPerfilAsync(usuarioId, ct);
        return Ok(perfil);
    }

    /// <summary>
    /// Actualiza los datos personales del usuario autenticado.
    /// </summary>
    [HttpPut("perfil")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> ActualizarPerfil([FromBody] ActualizarPerfilDto dto, CancellationToken ct)
    {
        var usuarioId = this.ObtenerUsuarioId();
        var perfil = await _authService.ActualizarPerfilAsync(usuarioId, dto, ct);
        return Ok(perfil);
    }
}
