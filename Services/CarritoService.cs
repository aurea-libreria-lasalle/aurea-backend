using AureaApi.DTOs.Carrito;
using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

// Errores de negocio (los traduce BusinessExceptionFilter):
// ArgumentException → 400, KeyNotFoundException → 404, InvalidOperationException → 409
public class CarritoService : ICarritoService
{
    private readonly ICarritoRepository _repository;
    private readonly IProductoRepository _productoRepository;

    public CarritoService(ICarritoRepository repository, IProductoRepository productoRepository)
    {
        _repository = repository;
        _productoRepository = productoRepository;
    }

    public async Task<CarritoDto> ObtenerCarritoAsync(int usuarioId, CancellationToken ct = default)
    {
        var carrito = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);

        // Sin carrito todavía = carrito vacío con todo en ceros
        if(carrito == null)
            return new CarritoDto();

        return await ArmarDtoAsync(carrito.Id, ct);
    }

    public async Task<CarritoDto> AgregarItemAsync(int usuarioId, AgregarCarritoItemDto dto, CancellationToken ct = default)
    {
        if(dto.Cantidad < 1)
            throw new ArgumentException("La cantidad debe ser al menos 1.");

        var producto = await _productoRepository.ObtenerPorIdAsync(dto.ProductoId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el producto con Id {dto.ProductoId}.");

        var carrito = await ObtenerOCrearCarritoAsync(usuarioId, ct);

        // Sin duplicados: si el producto ya está, se suma la cantidad en el mismo renglón
        var detalle = await _repository.ObtenerDetallePorProductoAsync(carrito.Id, producto.Id, ct);
        var cantidadTotal = (detalle?.Cantidad ?? 0) + dto.Cantidad;

        ValidarStock(producto, cantidadTotal);

        if(detalle == null)
        {
            await _repository.AgregarDetalleAsync(new DetalleCarrito
            {
                CarritoId = carrito.Id,
                ProductoId = producto.Id,
                Cantidad = cantidadTotal
            }, ct);
        }
        else
        {
            detalle.Cantidad = cantidadTotal;
        }

        carrito.FechaActualizacion = DateTime.UtcNow;
        await _repository.GuardarCambiosAsync(ct);
        return await ArmarDtoAsync(carrito.Id, ct);
    }

    public async Task<CarritoDto> ActualizarCantidadItemAsync(int usuarioId, int itemId, ActualizarCarritoItemDto dto, CancellationToken ct = default)
    {
        if(dto.Cantidad < 1)
            throw new ArgumentException("La cantidad debe ser al menos 1.");

        var (carrito, detalle) = await ObtenerDetalleDelUsuarioAsync(usuarioId, itemId, ct);

        var producto = await _productoRepository.ObtenerPorIdAsync(detalle.ProductoId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el producto con Id {detalle.ProductoId}.");

        ValidarStock(producto, dto.Cantidad);

        detalle.Cantidad = dto.Cantidad;
        carrito.FechaActualizacion = DateTime.UtcNow;
        await _repository.GuardarCambiosAsync(ct);
        return await ArmarDtoAsync(carrito.Id, ct);
    }

    public async Task EliminarItemAsync(int usuarioId, int itemId, CancellationToken ct = default)
    {
        var (carrito, detalle) = await ObtenerDetalleDelUsuarioAsync(usuarioId, itemId, ct);

        _repository.EliminarDetalle(detalle);
        carrito.FechaActualizacion = DateTime.UtcNow;
        await _repository.GuardarCambiosAsync(ct);
    }

    public async Task VaciarCarritoAsync(int usuarioId, CancellationToken ct = default)
    {
        var carrito = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);
        if(carrito == null)
            return;

        var detalles = await _repository.ObtenerDetallesAsync(carrito.Id, ct);
        _repository.EliminarDetalles(detalles);
        carrito.FechaActualizacion = DateTime.UtcNow;
        await _repository.GuardarCambiosAsync(ct);
    }

    // Stock: no se agregan productos inactivos, sin existencias ni más piezas de las que hay
    private static void ValidarStock(Producto producto, int cantidad)
    {
        if(!producto.Activo)
            throw new InvalidOperationException($"\"{producto.Nombre}\" ya no está disponible.");

        if(producto.Stock <= 0)
            throw new InvalidOperationException($"\"{producto.Nombre}\" está agotado.");

        if(cantidad > producto.Stock)
            throw new InvalidOperationException(
                $"Solo hay {producto.Stock} pieza(s) de \"{producto.Nombre}\" y pediste {cantidad}.");
    }

    // Un carrito por usuario (índice único en Carrito.UsuarioId): se crea la primera vez que agrega algo
    private async Task<Carrito> ObtenerOCrearCarritoAsync(int usuarioId, CancellationToken ct)
    {
        var carrito = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);
        if(carrito != null)
            return carrito;

        carrito = new Carrito { UsuarioId = usuarioId, FechaActualizacion = DateTime.UtcNow };
        await _repository.AgregarAsync(carrito, ct);
        await _repository.GuardarCambiosAsync(ct);
        return carrito;
    }

    // Propiedad del recurso: el renglón tiene que estar en el carrito del usuario del token
    private async Task<(Carrito, DetalleCarrito)> ObtenerDetalleDelUsuarioAsync(int usuarioId, int itemId, CancellationToken ct)
    {
        var carrito = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el artículo con Id {itemId} en tu carrito.");

        var detalle = await _repository.ObtenerDetalleAsync(carrito.Id, itemId, ct)
            ?? throw new KeyNotFoundException($"No se encontró el artículo con Id {itemId} en tu carrito.");

        return (carrito, detalle);
    }

    // Cálculo en servidor: los precios salen de la base, nunca del front
    private async Task<CarritoDto> ArmarDtoAsync(int carritoId, CancellationToken ct)
    {
        var detalles = await _repository.ObtenerDetallesAsync(carritoId, ct);
        var productos = (await _productoRepository.ObtenerPorIdsAsync(detalles.Select(d => d.ProductoId), ct))
            .ToDictionary(p => p.Id);

        var items = detalles
            .Where(d => productos.ContainsKey(d.ProductoId))
            .Select(d =>
            {
                var producto = productos[d.ProductoId];
                return new CarritoItemDto
                {
                    Id = d.Id,
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    PrecioUnitario = producto.Precio,
                    Stock = producto.Stock,
                    ImagenUrl = producto.ImagenUrl,
                    Cantidad = d.Cantidad,
                    Subtotal = producto.Precio * d.Cantidad
                };
            })
            .ToList();

        var subtotal = items.Sum(i => i.Subtotal);
        var envio = CalculoEnvio.Calcular(subtotal);

        return new CarritoDto
        {
            Items = items,
            Subtotal = subtotal,
            CostoEnvio = envio,
            Total = subtotal + envio
        };
    }
}
