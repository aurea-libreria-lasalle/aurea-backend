using AureaApi.Data;
using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Repositories;

public class DireccionSQLRepository : IDireccionRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public DireccionSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Direccion>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        return await _context.Direcciones
            .Where(d => d.UsuarioId == usuarioId)
            .OrderByDescending(d => d.Predeterminada)
            .ThenBy(d => d.Id)
            .ToListAsync(ct);
    }

    // Propiedad del recurso: solo encuentra la dirección si es del usuario del token
    public async Task<Direccion?> ObtenerPorIdAsync(int usuarioId, int id, CancellationToken ct = default)
    {
        return await _context.Direcciones
            .FirstOrDefaultAsync(d => d.Id == id && d.UsuarioId == usuarioId, ct);
    }

    public async Task<bool> TienePedidosAsync(int id, CancellationToken ct = default)
    {
        return await _context.Pedidos.AnyAsync(p => p.DireccionId == id, ct);
    }

    public async Task AgregarAsync(Direccion direccion, CancellationToken ct = default)
    {
        direccion.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente
        await _context.Direcciones.AddAsync(direccion, ct);
    }

    public void Eliminar(Direccion direccion)
    {
        _context.Direcciones.Remove(direccion);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
