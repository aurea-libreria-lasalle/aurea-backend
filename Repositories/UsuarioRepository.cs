using AureaAPi.Models;

namespace AureaAPi.Repositories;

public interface IUsuarioRepository
{
    List<Mision> ObtenerTodas();
    Mision? ObtenerPorId(int id);
    Mision Agregar(Mision nueva);
    bool Actualizar(int id, Mision mision);
    bool Eliminar(int id);
}