using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

public class CarritoService : ICarritoService
{
    private readonly ICarritoRepository _repository;

    public CarritoService(ICarritoRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Carrito carrito)
    {
        if(carrito.UsuarioId <= 0)
            throw new ArgumentException("Usuario obligatorio");
    }

    public List<Carrito> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Carrito? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Carrito Agregar(Carrito nuevo)
    {
        Validar(nuevo);
        nuevo.FechaActualizacion = DateOnly.FromDateTime(DateTime.UtcNow);
        return _repository.Agregar(nuevo);
    }

    public bool Actualizar(int id, Carrito actualizado)
    {
        Validar(actualizado);

        var actual = _repository.ObtenerPorId(id);
        if(actual == null)
            return false;

        // Campos que no se cambian al actualizar: se conservan los guardados
        actualizado.UsuarioId = actual.UsuarioId;
        actualizado.FechaActualizacion = DateOnly.FromDateTime(DateTime.UtcNow);

        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        var carrito = _repository.ObtenerPorId(id);

        if(carrito == null)
            return false;

        return _repository.Eliminar(id);
    }
}
