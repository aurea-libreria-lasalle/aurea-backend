using AureaApi.DTOs.Admin;
using AureaApi.DTOs.Pedidos;
using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

// Errores de negocio (los traduce BusinessExceptionFilter):
// ArgumentException → 400, KeyNotFoundException → 404, InvalidOperationException → 409
public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repository;
    private readonly ICarritoRepository _carritoRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IDireccionRepository _direccionRepository;

    // Cambios de estado que puede hacer el administrador; cualquier otro responde 409.
    // Un pedido Cancelado o Entregado no aparece como origen: ya no se mueve.
    private static readonly HashSet<(EstadoPedido De, EstadoPedido A)> TransicionesAdmin =
    [
        (EstadoPedido.Pendiente, EstadoPedido.Pagado),
        (EstadoPedido.Pagado, EstadoPedido.Enviado),
        (EstadoPedido.Enviado, EstadoPedido.Entregado),
        (EstadoPedido.Pendiente, EstadoPedido.Cancelado),
        (EstadoPedido.Pagado, EstadoPedido.Cancelado) // solo antes del envío
    ];

    public PedidoService(
        IPedidoRepository repository,
        ICarritoRepository carritoRepository,
        IProductoRepository productoRepository,
        IDireccionRepository direccionRepository)
    {
        _repository = repository;
        _carritoRepository = carritoRepository;
        _productoRepository = productoRepository;
        _direccionRepository = direccionRepository;
    }

    public async Task<List<PedidoDto>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        var pedidos = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);
        return await ADtosAsync(pedidos, ct);
    }

    public async Task<PedidoDto?> ObtenerPorIdAsync(int usuarioId, int id, CancellationToken ct = default)
    {
        // Pedido ajeno = null → el controller responde 404
        var pedido = await _repository.ObtenerPorIdYUsuarioAsync(usuarioId, id, ct);
        if(pedido == null)
            return null;

        return (await ADtosAsync([pedido], ct))[0];
    }

    // Checkout: todo o nada. Si cualquier paso falla, la transacción se revierte
    // y la base queda como estaba (sin pedido, con el mismo stock y el mismo carrito).
    public async Task<PedidoDto> CrearPedidoAsync(int usuarioId, CrearPedidoDto dto, CancellationToken ct = default)
    {
        if(!Enum.TryParse<MetodoPago>(dto.MetodoPago, false, out var metodoPago) || !Enum.IsDefined(metodoPago))
            throw new ArgumentException("El método de pago debe ser Tarjeta, Transferencia o ContraEntrega.");

        await using var transaccion = await _repository.IniciarTransaccionAsync(ct);

        try
        {
            // 1. Validar: carrito con artículos, dirección del usuario y stock suficiente
            var carrito = await _carritoRepository.ObtenerPorUsuarioAsync(usuarioId, ct);
            var detallesCarrito = carrito == null
                ? []
                : await _carritoRepository.ObtenerDetallesAsync(carrito.Id, ct);

            if(detallesCarrito.Count == 0)
                throw new InvalidOperationException("Tu carrito está vacío.");

            var direccion = await _direccionRepository.ObtenerPorIdAsync(usuarioId, dto.DireccionId, ct)
                ?? throw new KeyNotFoundException($"No se encontró la dirección con Id {dto.DireccionId}.");

            var productos = (await _productoRepository.ObtenerPorIdsAsync(detallesCarrito.Select(d => d.ProductoId), ct))
                .ToDictionary(p => p.Id);

            foreach(var detalle in detallesCarrito)
            {
                if(!productos.TryGetValue(detalle.ProductoId, out var producto) || !producto.Activo)
                    throw new InvalidOperationException("Un libro de tu carrito ya no está disponible.");

                if(detalle.Cantidad > producto.Stock)
                    throw new InvalidOperationException(
                        $"Stock insuficiente de \"{producto.Nombre}\": hay {producto.Stock} y pediste {detalle.Cantidad}.");
            }

            // 2. Calcular: importes con los precios actuales de la base
            var subtotal = detallesCarrito.Sum(d => productos[d.ProductoId].Precio * d.Cantidad);
            var envio = CalculoEnvio.Calcular(subtotal);

            // 3. Generar: pedido con folio único y sus detalles con el precio del momento
            var pedido = new Pedido
            {
                Folio = $"TMP-{Guid.NewGuid():N}", // provisional: el folio real usa el Id que asigna la base
                UsuarioId = usuarioId,
                DireccionId = direccion.Id,
                Fecha = DateTime.UtcNow,
                Subtotal = subtotal,
                CostoEnvio = envio,
                Total = subtotal + envio,
                MetodoPago = metodoPago,
                Estado = EstadoPedido.Pendiente
            };

            await _repository.AgregarAsync(pedido, ct);
            await _repository.GuardarCambiosAsync(ct);

            pedido.Folio = $"AU-{pedido.Id:D6}"; // ej. AU-000128

            var detallesPedido = detallesCarrito.Select(d => new DetallePedido
            {
                PedidoId = pedido.Id,
                ProductoId = d.ProductoId,
                Cantidad = d.Cantidad,
                PrecioUnitario = productos[d.ProductoId].Precio, // se congela: si luego cambia el precio, el pedido no
                Subtotal = productos[d.ProductoId].Precio * d.Cantidad
            }).ToList();

            await _repository.AgregarDetallesAsync(detallesPedido, ct);

            // 4. Confirmar: descontar stock (de forma atómica) y vaciar el carrito
            foreach(var detalle in detallesCarrito)
            {
                var descontado = await _productoRepository.DescontarStockAsync(detalle.ProductoId, detalle.Cantidad, ct);
                if(!descontado)
                    throw new InvalidOperationException(
                        $"Stock insuficiente de \"{productos[detalle.ProductoId].Nombre}\": otra compra se llevó las últimas piezas.");
            }

            _carritoRepository.EliminarDetalles(detallesCarrito);
            carrito!.FechaActualizacion = DateTime.UtcNow;

            await _repository.GuardarCambiosAsync(ct);
            await transaccion.CommitAsync(ct);

            return ADto(pedido, detallesPedido, productos);
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    // El cliente solo cancela sus propios pedidos y solo mientras estén Pendientes
    public async Task<PedidoDto> CancelarPorUsuarioAsync(int usuarioId, int id, CancellationToken ct = default)
    {
        var pedido = await _repository.ObtenerPorIdYUsuarioAsync(usuarioId, id, ct)
            ?? throw new KeyNotFoundException($"No se encontró el pedido con Id {id}.");

        if(pedido.Estado != EstadoPedido.Pendiente)
            throw new InvalidOperationException(
                $"Solo puedes cancelar pedidos pendientes; este pedido está {pedido.Estado}.");

        await CancelarYDevolverStockAsync(pedido, ct);
        return (await ADtosAsync([pedido], ct))[0];
    }

    public async Task<List<PedidoDto>> ObtenerTodosAdminAsync(string? estado = null, CancellationToken ct = default)
    {
        EstadoPedido? filtro = null;

        if(!string.IsNullOrWhiteSpace(estado))
            filtro = ConvertirEstado(estado);

        var pedidos = await _repository.ObtenerTodosAsync(filtro, ct);
        return await ADtosAsync(pedidos, ct);
    }

    public async Task<PedidoDto> CambiarEstadoAdminAsync(int id, CambiarEstadoPedidoDto dto, CancellationToken ct = default)
    {
        var nuevo = ConvertirEstado(dto.Estado);

        var pedido = await _repository.ObtenerPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"No se encontró el pedido con Id {id}.");

        if(!TransicionesAdmin.Contains((pedido.Estado, nuevo)))
            throw new InvalidOperationException($"No se puede pasar un pedido de {pedido.Estado} a {nuevo}.");

        if(nuevo == EstadoPedido.Cancelado)
        {
            await CancelarYDevolverStockAsync(pedido, ct);
        }
        else
        {
            pedido.Estado = nuevo;
            await _repository.GuardarCambiosAsync(ct);
        }

        return (await ADtosAsync([pedido], ct))[0];
    }

    // Al cancelar, el stock se devuelve una sola vez: como un pedido Cancelado ya no cambia
    // de estado, este método no puede volver a ejecutarse para el mismo pedido.
    // Estado y stock se guardan en el mismo SaveChanges, así que es todo o nada.
    private async Task CancelarYDevolverStockAsync(Pedido pedido, CancellationToken ct)
    {
        var detalles = await _repository.ObtenerDetallesAsync([pedido.Id], ct);
        var productos = (await _productoRepository.ObtenerPorIdsAsync(detalles.Select(d => d.ProductoId), ct))
            .ToDictionary(p => p.Id);

        foreach(var detalle in detalles)
        {
            if(productos.TryGetValue(detalle.ProductoId, out var producto))
                producto.Stock += detalle.Cantidad;
        }

        pedido.Estado = EstadoPedido.Cancelado;
        await _repository.GuardarCambiosAsync(ct);
    }

    private static EstadoPedido ConvertirEstado(string estado)
    {
        if(!Enum.TryParse<EstadoPedido>(estado, false, out var resultado) || !Enum.IsDefined(resultado))
            throw new ArgumentException("El estado debe ser Pendiente, Pagado, Enviado, Entregado o Cancelado.");

        return resultado;
    }

    // Convierte varios pedidos a DTO cargando sus detalles y nombres de producto en 2 consultas
    private async Task<List<PedidoDto>> ADtosAsync(List<Pedido> pedidos, CancellationToken ct)
    {
        if(pedidos.Count == 0)
            return [];

        var detalles = await _repository.ObtenerDetallesAsync(pedidos.Select(p => p.Id), ct);
        var productos = (await _productoRepository.ObtenerPorIdsAsync(detalles.Select(d => d.ProductoId), ct))
            .ToDictionary(p => p.Id);

        var detallesPorPedido = detalles.ToLookup(d => d.PedidoId);

        return pedidos.Select(p => ADto(p, detallesPorPedido[p.Id], productos)).ToList();
    }

    private static PedidoDto ADto(Pedido pedido, IEnumerable<DetallePedido> detalles, Dictionary<int, Producto> productos) => new()
    {
        Id = pedido.Id,
        Folio = pedido.Folio,
        Fecha = pedido.Fecha,
        Subtotal = pedido.Subtotal,
        CostoEnvio = pedido.CostoEnvio,
        Total = pedido.Total,
        MetodoPago = pedido.MetodoPago.ToString(),
        Estado = pedido.Estado.ToString(),
        DireccionId = pedido.DireccionId,
        Detalles = detalles.Select(d => new DetallePedidoDto
        {
            Id = d.Id,
            ProductoId = d.ProductoId,
            NombreProducto = productos.TryGetValue(d.ProductoId, out var producto) ? producto.Nombre : "",
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal
        }).ToList()
    };
}
