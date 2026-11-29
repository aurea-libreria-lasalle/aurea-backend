using AureaApi.Data;
using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Repositories;

public class CategoriaSQLRepository : ICategoriaRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public CategoriaSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> ObtenerTodasAsync(bool incluirInactivas, CancellationToken ct = default)
    {
        var consulta = _context.Categorias.AsQueryable();

        if(!incluirInactivas)
            consulta = consulta.Where(c => c.Activa);

        return await consulta.OrderBy(c => c.Nombre).ToListAsync(ct);
    }

    public async Task<Categoria?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Categorias.FindAsync([id], ct);
    }

    public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null, CancellationToken ct = default)
    {
        // SQL Server compara sin distinguir mayúsculas, así que "Aventura" y "aventura" cuentan como repetidas
        return await _context.Categorias
            .AnyAsync(c => c.Nombre == nombre && c.Id != excluirId, ct);
    }

    public async Task AgregarAsync(Categoria categoria, CancellationToken ct = default)
    {
        categoria.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente
        await _context.Categorias.AddAsync(categoria, ct);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
