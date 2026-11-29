using AureaApi.DTOs.Carrito;

namespace AureaApi.Services;

/// <summary>
/// Contrato de negocio para el carrito de compras y cálculo de envío/totales en servidor.
/// </summary>
public interface ICarritoService
{
    Task<CarritoDto> ObtenerCarritoAsync(int usuarioId, CancellationToken ct = default);
    Task<CarritoDto> AgregarItemAsync(int usuarioId, AgregarCarritoItemDto dto, CancellationToken ct = default);
    Task<CarritoDto> ActualizarCantidadItemAsync(int usuarioId, int itemId, ActualizarCarritoItemDto dto, CancellationToken ct = default);
    Task EliminarItemAsync(int usuarioId, int itemId, CancellationToken ct = default);
    Task VaciarCarritoAsync(int usuarioId, CancellationToken ct = default);
}
