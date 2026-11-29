using AureaApi.DTOs.Productos;
using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

// Errores de negocio (los traduce BusinessExceptionFilter):
// ArgumentException → 400, KeyNotFoundException → 404, InvalidOperationException → 409
public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProductoService(IProductoRepository repository, ICategoriaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<ProductoDto>> ObtenerTodosAsync(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false, CancellationToken ct = default)
    {
        var productos = await _repository.ObtenerTodosAsync(categoriaId, buscar, incluirInactivos, ct);
        return await ADtosAsync(productos, ct);
    }

    public async Task<ProductoDto?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var producto = await _repository.ObtenerPorIdAsync(id, ct);
        if(producto == null)
            return null;

        return (await ADtosAsync([producto], ct))[0];
    }

    public async Task<ProductoDto> CrearAsync(CrearProductoDto dto, CancellationToken ct = default)
    {
        await ValidarAsync(dto, ct);

        var producto = new Producto
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl.Trim(),
            CategoriaId = dto.CategoriaId,
            Activo = true,
            FechaAlta = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        await _repository.AgregarAsync(producto, ct);
        await _repository.GuardarCambiosAsync(ct);
        return (await ADtosAsync([producto], ct))[0];
    }

    public async Task<ProductoDto> ActualizarAsync(int id, ActualizarProductoDto dto, CancellationToken ct = default)
    {
        var producto = await _repository.ObtenerPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"No se encontró el producto con Id {id}.");

        await ValidarAsync(dto, ct);

        // FechaAlta no se cambia: es la fecha en que se dio de alta el producto
        producto.Nombre = dto.Nombre.Trim();
        producto.Descripcion = dto.Descripcion.Trim();
        producto.Precio = dto.Precio;
        producto.Stock = dto.Stock;
        producto.ImagenUrl = dto.ImagenUrl.Trim();
        producto.CategoriaId = dto.CategoriaId;
        producto.Activo = dto.Activo;

        await _repository.GuardarCambiosAsync(ct);
        return (await ADtosAsync([producto], ct))[0];
    }

    // No se borra: se desactiva para conservar los pedidos que ya lo incluyen
    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var producto = await _repository.ObtenerPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"No se encontró el producto con Id {id}.");

        producto.Activo = false;
        await _repository.GuardarCambiosAsync(ct);
    }

    public async Task<List<ProductoDto>> ObtenerStockBajoAsync(int umbral = 5, CancellationToken ct = default)
    {
        var productos = await _repository.ObtenerStockBajoAsync(umbral, ct);
        return await ADtosAsync(productos, ct);
    }

    private async Task ValidarAsync(CrearProductoDto dto, CancellationToken ct)
    {
        if(string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del libro es obligatorio.");

        if(dto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero.");

        if(dto.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId, ct);
        if(categoria == null || !categoria.Activa)
            throw new ArgumentException("La categoría no existe o está inactiva.");
    }

    // Convierte a DTO agregando el nombre de la categoría
    private async Task<List<ProductoDto>> ADtosAsync(List<Producto> productos, CancellationToken ct)
    {
        var categorias = (await _categoriaRepository.ObtenerTodasAsync(true, ct))
            .ToDictionary(c => c.Id, c => c.Nombre);

        return productos.Select(p => new ProductoDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            Precio = p.Precio,
            Stock = p.Stock,
            ImagenUrl = p.ImagenUrl,
            CategoriaId = p.CategoriaId,
            CategoriaNombre = categorias.GetValueOrDefault(p.CategoriaId, ""),
            Activo = p.Activo,
            FechaAlta = p.FechaAlta.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
        }).ToList();
    }
}
