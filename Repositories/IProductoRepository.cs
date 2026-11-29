using AureaApi.Models;

namespace AureaApi.Repositories;

public interface IProductoRepository
{
    Task<List<Producto>> ObtenerTodosAsync(int? categoriaId, string? buscar, bool incluirInactivos, CancellationToken ct = default);
    Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<List<Producto>> ObtenerPorIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<List<Producto>> ObtenerStockBajoAsync(int umbral, CancellationToken ct = default);
    Task<bool> DescontarStockAsync(int productoId, int cantidad, CancellationToken ct = default);
    Task AgregarAsync(Producto producto, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}
