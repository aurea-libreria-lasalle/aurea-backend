using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Producto producto)
    {
        if(string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("Nombre obligatorio");

        if(producto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a 0");

        if(producto.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo");

        if(producto.CategoriaId <= 0)
            throw new ArgumentException("Categoría obligatoria");
    }

    public List<Producto> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Producto Agregar(Producto nuevo)
    {
        Validar(nuevo);
        nuevo.FechaAlta = DateOnly.FromDateTime(DateTime.UtcNow);
        return _repository.Agregar(nuevo);
    }

    public bool Actualizar(int id, Producto actualizado)
    {
        Validar(actualizado);

        var actual = _repository.ObtenerPorId(id);
        if(actual == null)
            return false;

        // Campos que no se cambian al actualizar: se conservan los guardados
        actualizado.FechaAlta = actual.FechaAlta;

        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        var producto = _repository.ObtenerPorId(id);

        if(producto == null)
            return false;

        return _repository.Eliminar(id);
    }
}
