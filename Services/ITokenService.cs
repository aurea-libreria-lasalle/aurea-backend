using AureaApi.Models;

namespace AureaApi.Services;

// Genera el JWT del usuario que inicia sesión. La implementación (TokenService: clave en
// user-secrets, expiración, claims de Id y Rol) es parte de B4 · Seguridad e integración.
// El token debe incluir el claim NameIdentifier con el Id, que es el que lee ObtenerUsuarioId(),
// y el claim Role con el texto del rol ("Cliente" o "Administrador").
public interface ITokenService
{
    string GenerarToken(Usuario usuario);
}
