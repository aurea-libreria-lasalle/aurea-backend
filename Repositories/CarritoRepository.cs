using AureaApi.Models;

namespace AureaApi.Repositories;

// El carrito también maneja sus renglones (DetalleCarrito), porque no tienen vida propia
public interface ICarritoRepository
{
    Task<Carrito?> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default);
    Task<List<DetalleCarrito>> ObtenerDetallesAsync(int carritoId, CancellationToken ct = default);
    Task<DetalleCarrito?> ObtenerDetalleAsync(int carritoId, int detalleId, CancellationToken ct = default);
    Task<DetalleCarrito?> ObtenerDetallePorProductoAsync(int carritoId, int productoId, CancellationToken ct = default);
    Task AgregarAsync(Carrito carrito, CancellationToken ct = default);
    Task AgregarDetalleAsync(DetalleCarrito detalle, CancellationToken ct = default);
    void EliminarDetalle(DetalleCarrito detalle);
    void EliminarDetalles(IEnumerable<DetalleCarrito> detalles);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}
