using AureaApi.Models;

namespace AureaApi.Services;

public interface IUsuarioService
{
    List<Usuario> ObtenerTodos();
    Usuario? ObtenerPorId(int id);
    Usuario Agregar(Usuario nuevo);
    bool Actualizar(int id, Usuario usuario);
    bool Eliminar(int id);
}
