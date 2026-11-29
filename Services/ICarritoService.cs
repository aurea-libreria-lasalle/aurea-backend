using AureaApi.Models;

namespace AureaApi.Services;

public interface ICarritoService
{
    List<Carrito> ObtenerTodos();
    Carrito? ObtenerPorId(int id);
    Carrito Agregar(Carrito nuevo);
    bool Actualizar(int id, Carrito carrito);
    bool Eliminar(int id);
}
