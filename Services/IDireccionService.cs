using AureaApi.DTOs.Direcciones;

namespace AureaApi.Services;

/// <summary>
/// Contrato de negocio para las direcciones de envío de cada usuario.
/// </summary>
public interface IDireccionService
{
    Task<List<DireccionDto>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default);
    Task<DireccionDto?> ObtenerPorIdAsync(int usuarioId, int id, CancellationToken ct = default);
    Task<DireccionDto> CrearAsync(int usuarioId, CrearDireccionDto dto, CancellationToken ct = default);
    Task<DireccionDto> ActualizarAsync(int usuarioId, int id, ActualizarDireccionDto dto, CancellationToken ct = default);
    Task EliminarAsync(int usuarioId, int id, CancellationToken ct = default);
}
