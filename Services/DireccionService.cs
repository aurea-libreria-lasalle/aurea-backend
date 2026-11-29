using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository _repository;

    public DireccionService(IDireccionRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Direccion direccion)
    {
        if(direccion.UsuarioId <= 0)
            throw new ArgumentException("Usuario obligatorio");

        if(string.IsNullOrWhiteSpace(direccion.Calle))
            throw new ArgumentException("Calle obligatoria");

        if(string.IsNullOrWhiteSpace(direccion.NumeroExterior))
            throw new ArgumentException("Número exterior obligatorio");

        if(string.IsNullOrWhiteSpace(direccion.Colonia))
            throw new ArgumentException("Colonia obligatoria");

        if(string.IsNullOrWhiteSpace(direccion.Ciudad))
            throw new ArgumentException("Ciudad obligatoria");

        if(string.IsNullOrWhiteSpace(direccion.Estado))
            throw new ArgumentException("Estado obligatorio");

        if(direccion.CodigoPostal.Length != 5 || !direccion.CodigoPostal.All(char.IsDigit))
            throw new ArgumentException("El código postal debe tener 5 dígitos");
    }

    public List<Direccion> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Direccion? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Direccion Agregar(Direccion nuevo)
    {
        Validar(nuevo);
        return _repository.Agregar(nuevo);
    }

    public bool Actualizar(int id, Direccion actualizado)
    {
        Validar(actualizado);

        var actual = _repository.ObtenerPorId(id);
        if(actual == null)
            return false;

        // Campos que no se cambian al actualizar: se conservan los guardados
        actualizado.UsuarioId = actual.UsuarioId;

        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        var direccion = _repository.ObtenerPorId(id);

        if(direccion == null)
            return false;

        return _repository.Eliminar(id);
    }
}
