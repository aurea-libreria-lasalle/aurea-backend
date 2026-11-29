using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repository;

    public PedidoService(IPedidoRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Pedido pedido)
    {
        if(pedido.UsuarioId <= 0)
            throw new ArgumentException("Usuario obligatorio");

        if(pedido.DireccionId <= 0)
            throw new ArgumentException("Dirección obligatoria");

        if(pedido.Subtotal < 0 || pedido.CostoEnvio < 0)
            throw new ArgumentException("Los montos no pueden ser negativos");

        if(pedido.Total != pedido.Subtotal + pedido.CostoEnvio)
            throw new ArgumentException("El total debe ser subtotal + costo de envío");

        if(!Enum.IsDefined(pedido.MetodoPago))
            throw new ArgumentException("Método de pago no válido");
    }

    public List<Pedido> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Pedido? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Pedido Agregar(Pedido nuevo)
    {
        Validar(nuevo);
        nuevo.Fecha = DateOnly.FromDateTime(DateTime.UtcNow);
        return _repository.Agregar(nuevo);
    }

    public bool Actualizar(int id, Pedido actualizado)
    {
        Validar(actualizado);

        var actual = _repository.ObtenerPorId(id);
        if(actual == null)
            return false;

        // Campos que no se cambian al actualizar: se conservan los guardados
        actualizado.Folio = actual.Folio;
        actualizado.UsuarioId = actual.UsuarioId;
        actualizado.Fecha = actual.Fecha;

        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        var pedido = _repository.ObtenerPorId(id);

        if(pedido == null)
            return false;

        return _repository.Eliminar(id);
    }
}
