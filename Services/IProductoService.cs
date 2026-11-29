using AureaApi.DTOs.Productos;

namespace AureaApi.Services;

/// <summary>
/// Contrato de negocio para el catálogo y administración de libros.
/// </summary>
public interface IProductoService
{
    Task<List<ProductoDto>> ObtenerTodosAsync(int? categoriaId = null, string? buscar = null, bool incluirInactivos = false, CancellationToken ct = default);
    Task<ProductoDto?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<ProductoDto> CrearAsync(CrearProductoDto dto, CancellationToken ct = default);
    Task<ProductoDto> ActualizarAsync(int id, ActualizarProductoDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
    Task<List<ProductoDto>> ObtenerStockBajoAsync(int umbral = 5, CancellationToken ct = default);
}
