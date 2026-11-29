using AureaApi.Models;

namespace AureaApi.Repositories;

public interface IProductoRepository
{
    List<Producto> ObtenerTodos();
    Producto? ObtenerPorId(int id);
    Producto Agregar(Producto nuevo);
    bool Actualizar(int id, Producto producto);
    bool Eliminar(int id);
}
