using AureaApi.Data;
using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Repositories;

public class CarritoSQLRepository : ICarritoRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public CarritoSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Carrito?> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        return await _context.Carritos.FirstOrDefaultAsync(c => c.UsuarioId == usuarioId, ct);
    }

    public async Task<List<DetalleCarrito>> ObtenerDetallesAsync(int carritoId, CancellationToken ct = default)
    {
        return await _context.DetallesCarrito
            .Where(d => d.CarritoId == carritoId)
            .OrderBy(d => d.Id)
            .ToListAsync(ct);
    }

    // Solo encuentra el renglón si pertenece al carrito indicado (el del usuario del token)
    public async Task<DetalleCarrito?> ObtenerDetalleAsync(int carritoId, int detalleId, CancellationToken ct = default)
    {
        return await _context.DetallesCarrito
            .FirstOrDefaultAsync(d => d.Id == detalleId && d.CarritoId == carritoId, ct);
    }

    public async Task<DetalleCarrito?> ObtenerDetallePorProductoAsync(int carritoId, int productoId, CancellationToken ct = default)
    {
        return await _context.DetallesCarrito
            .FirstOrDefaultAsync(d => d.CarritoId == carritoId && d.ProductoId == productoId, ct);
    }

    public async Task AgregarAsync(Carrito carrito, CancellationToken ct = default)
    {
        carrito.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente
        await _context.Carritos.AddAsync(carrito, ct);
    }

    public async Task AgregarDetalleAsync(DetalleCarrito detalle, CancellationToken ct = default)
    {
        detalle.Id = 0;
        await _context.DetallesCarrito.AddAsync(detalle, ct);
    }

    public void EliminarDetalle(DetalleCarrito detalle)
    {
        _context.DetallesCarrito.Remove(detalle);
    }

    public void EliminarDetalles(IEnumerable<DetalleCarrito> detalles)
    {
        _context.DetallesCarrito.RemoveRange(detalles);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
