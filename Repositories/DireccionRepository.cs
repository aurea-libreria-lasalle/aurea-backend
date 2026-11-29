using AureaApi.Models;

namespace AureaApi.Repositories;

public interface IDireccionRepository
{
    Task<List<Direccion>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default);
    Task<Direccion?> ObtenerPorIdAsync(int usuarioId, int id, CancellationToken ct = default);
    Task<bool> TienePedidosAsync(int id, CancellationToken ct = default);
    Task AgregarAsync(Direccion direccion, CancellationToken ct = default);
    void Eliminar(Direccion direccion);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}
