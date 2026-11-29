using AureaApi.DTOs.Admin;
using AureaApi.DTOs.Pedidos;

namespace AureaApi.Services;

/// <summary>
/// Contrato de negocio para creación, consulta, cancelación y administración de pedidos.
/// </summary>
public interface IPedidoService
{
    Task<List<PedidoDto>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default);
    Task<PedidoDto?> ObtenerPorIdAsync(int usuarioId, int id, CancellationToken ct = default);
    Task<PedidoDto> CrearPedidoAsync(int usuarioId, CrearPedidoDto dto, CancellationToken ct = default);
    Task<PedidoDto> CancelarPorUsuarioAsync(int usuarioId, int id, CancellationToken ct = default);
    Task<List<PedidoDto>> ObtenerTodosAdminAsync(string? estado = null, CancellationToken ct = default);
    Task<PedidoDto> CambiarEstadoAdminAsync(int id, CambiarEstadoPedidoDto dto, CancellationToken ct = default);
}
