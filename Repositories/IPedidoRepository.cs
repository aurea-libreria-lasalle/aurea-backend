using AureaApi.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace AureaApi.Repositories;

// El pedido también maneja sus renglones (DetallePedido), porque no tienen vida propia
public interface IPedidoRepository
{
    Task<List<Pedido>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default);
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<Pedido?> ObtenerPorIdYUsuarioAsync(int usuarioId, int id, CancellationToken ct = default);
    Task<List<Pedido>> ObtenerTodosAsync(EstadoPedido? estado, CancellationToken ct = default);
    Task<List<DetallePedido>> ObtenerDetallesAsync(IEnumerable<int> pedidoIds, CancellationToken ct = default);
    Task AgregarAsync(Pedido pedido, CancellationToken ct = default);
    Task AgregarDetallesAsync(IEnumerable<DetallePedido> detalles, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);

    // Todos los repositories comparten el mismo AppDbContext por petición,
    // así que esta transacción también cubre los cambios a productos y al carrito
    Task<IDbContextTransaction> IniciarTransaccionAsync(CancellationToken ct = default);
}
