using AureaApi.Models;

namespace AureaApi.Repositories;

public interface IDireccionRepository
{
    List<Direccion> ObtenerTodos();
    Direccion? ObtenerPorId(int id);
    Direccion Agregar(Direccion nuevo);
    bool Actualizar(int id, Direccion direccion);
    bool Eliminar(int id);
}
