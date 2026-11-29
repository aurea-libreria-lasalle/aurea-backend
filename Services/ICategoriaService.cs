using AureaApi.DTOs.Categorias;

namespace AureaApi.Services;

/// <summary>
/// Contrato de negocio para la gestión de categorías de libros.
/// </summary>
public interface ICategoriaService
{
    Task<List<CategoriaDto>> ObtenerTodasAsync(bool incluirInactivas = false, CancellationToken ct = default);
    Task<CategoriaDto?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<CategoriaDto> CrearAsync(CrearCategoriaDto dto, CancellationToken ct = default);
    Task<CategoriaDto> ActualizarAsync(int id, ActualizarCategoriaDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
}
