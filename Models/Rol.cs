namespace AureaApi.Models;

// Se guarda como texto en la base; el JWT usa estos mismos nombres en [Authorize(Roles = "Administrador")]
public enum Rol
{
    Cliente,
    Administrador
}
