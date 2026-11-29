using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Categoria categoria)
    {
        if(string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new ArgumentException("Nombre obligatorio");
    }

    public List<Categoria> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Categoria Agregar(Categoria nuevo)
    {
        Validar(nuevo);
        return _repository.Agregar(nuevo);
    }

    public bool Actualizar(int id, Categoria actualizado)
    {
        Validar(actualizado);
        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        var categoria = _repository.ObtenerPorId(id);

        if(categoria == null)
            return false;

        return _repository.Eliminar(id);
    }
}
