using AureaApi.Data;
using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Usuarios.FindAsync([id], ct);
    }

    // El email ya llega normalizado (sin espacios y en minúsculas) desde AuthService
    public async Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public async Task<bool> ExisteEmailAsync(string email, int? excluirId = null, CancellationToken ct = default)
    {
        return await _context.Usuarios.AnyAsync(u => u.Email == email && u.Id != excluirId, ct);
    }

    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
    {
        usuario.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente
        await _context.Usuarios.AddAsync(usuario, ct);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
