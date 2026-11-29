using AureaApi.Models;

namespace AureaApi.Services;

public interface IPedidoService
{
    List<Pedido> ObtenerTodos();
    Pedido? ObtenerPorId(int id);
    Pedido Agregar(Pedido nuevo);
    bool Actualizar(int id, Pedido pedido);
    bool Eliminar(int id);
}
