using AureaApi.DTOs.Auth;

namespace AureaApi.Services;

/// <summary>
/// Contrato de negocio para registro, inicio de sesión y gestión del perfil del usuario.
/// </summary>
public interface IAuthService
{
    Task<UsuarioDto> RegistrarAsync(RegistroDto dto, CancellationToken ct = default);
    Task<LoginRespuestaDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    Task<UsuarioDto> ObtenerPerfilAsync(int usuarioId, CancellationToken ct = default);
    Task<UsuarioDto> ActualizarPerfilAsync(int usuarioId, ActualizarPerfilDto dto, CancellationToken ct = default);
}
