using AureaApi.Data;
using AureaApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AureaApi.Repositories;

public class PedidoSQLRepository : IPedidoRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public PedidoSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pedido>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        return await _context.Pedidos
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync(ct);
    }

    public async Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Pedidos.FindAsync([id], ct);
    }

    // Propiedad del recurso: un pedido ajeno se comporta como si no existiera (404)
    public async Task<Pedido?> ObtenerPorIdYUsuarioAsync(int usuarioId, int id, CancellationToken ct = default)
    {
        return await _context.Pedidos
            .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId, ct);
    }

    public async Task<List<Pedido>> ObtenerTodosAsync(EstadoPedido? estado, CancellationToken ct = default)
    {
        var consulta = _context.Pedidos.AsQueryable();

        if(estado.HasValue)
            consulta = consulta.Where(p => p.Estado == estado.Value);

        return await consulta.OrderByDescending(p => p.Fecha).ToListAsync(ct);
    }

    public async Task<List<DetallePedido>> ObtenerDetallesAsync(IEnumerable<int> pedidoIds, CancellationToken ct = default)
    {
        var ids = pedidoIds.Distinct().ToList();
        return await _context.DetallesPedido
            .Where(d => ids.Contains(d.PedidoId))
            .OrderBy(d => d.Id)
            .ToListAsync(ct);
    }

    public async Task AgregarAsync(Pedido pedido, CancellationToken ct = default)
    {
        pedido.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente
        await _context.Pedidos.AddAsync(pedido, ct);
    }

    public async Task AgregarDetallesAsync(IEnumerable<DetallePedido> detalles, CancellationToken ct = default)
    {
        await _context.DetallesPedido.AddRangeAsync(detalles, ct);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IDbContextTransaction> IniciarTransaccionAsync(CancellationToken ct = default)
    {
        return await _context.Database.BeginTransactionAsync(ct);
    }
}
