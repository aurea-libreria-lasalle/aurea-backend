using AureaApi.Data;
using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Producto>> ObtenerTodosAsync(int? categoriaId, string? buscar, bool incluirInactivos, CancellationToken ct = default)
    {
        var consulta = _context.Productos.AsQueryable();

        if(!incluirInactivos)
            consulta = consulta.Where(p => p.Activo);

        if(categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);

        if(!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(p => p.Nombre.Contains(texto) || p.Descripcion.Contains(texto));
        }

        return await consulta.OrderBy(p => p.Nombre).ToListAsync(ct);
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Productos.FindAsync([id], ct);
    }

    public async Task<List<Producto>> ObtenerPorIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var lista = ids.Distinct().ToList();
        return await _context.Productos.Where(p => lista.Contains(p.Id)).ToListAsync(ct);
    }

    public async Task<List<Producto>> ObtenerStockBajoAsync(int umbral, CancellationToken ct = default)
    {
        return await _context.Productos
            .Where(p => p.Activo && p.Stock <= umbral)
            .OrderBy(p => p.Stock)
            .ToListAsync(ct);
    }

    // Descuenta en un solo UPDATE ... WHERE Stock >= cantidad. Si dos compras llegan al mismo
    // tiempo por el último libro, SQL Server bloquea la fila y solo una cumple la condición:
    // la otra recibe 0 filas afectadas y su checkout se revierte. Así el stock nunca queda negativo.
    public async Task<bool> DescontarStockAsync(int productoId, int cantidad, CancellationToken ct = default)
    {
        var filas = await _context.Productos
            .Where(p => p.Id == productoId && p.Activo && p.Stock >= cantidad)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - cantidad), ct);

        return filas == 1;
    }

    public async Task AgregarAsync(Producto producto, CancellationToken ct = default)
    {
        producto.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente
        await _context.Productos.AddAsync(producto, ct);
    }

    public async Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
