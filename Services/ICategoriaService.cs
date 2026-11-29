using AureaApi.Models;

namespace AureaApi.Services;

public interface ICategoriaService
{
    List<Categoria> ObtenerTodos();
    Categoria? ObtenerPorId(int id);
    Categoria Agregar(Categoria nuevo);
    bool Actualizar(int id, Categoria categoria);
    bool Eliminar(int id);
}
