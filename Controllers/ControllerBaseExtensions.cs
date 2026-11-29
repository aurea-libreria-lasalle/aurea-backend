using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace AureaApi.Controllers;

/// <summary>
/// Extensiones compartidas para extraer de forma segura la identidad del usuario desde el token JWT.
/// </summary>
internal static class ControllerBaseExtensions
{
    /// <summary>
    /// Obtiene el identificador numérico del usuario autenticado a partir de los claims del JWT.
    /// </summary>
    public static int ObtenerUsuarioId(this ControllerBase controller)
    {
        var valor = controller.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? controller.User.FindFirstValue("sub")
            ?? controller.User.FindFirstValue("usuarioId")
            ?? controller.User.FindFirstValue("id");

        if (!int.TryParse(valor, out var usuarioId) || usuarioId <= 0)
        {
            throw new UnauthorizedAccessException("No se pudo identificar al usuario autenticado.");
        }

        return usuarioId;
    }
}
