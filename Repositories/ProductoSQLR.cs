using AureaApi.Data;
using AureaApi.Models;

namespace AureaApi.Repositories;

public class ProductoSQLRepository : IProductoRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public ProductoSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Producto> ObtenerTodos()
    {
        return _context.Productos.ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _context.Productos.Find(id);
    }

    public Producto Agregar(Producto producto)
    {
        producto.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente

        _context.Productos.Add(producto);
        _context.SaveChanges();

        return producto;
    }

    public bool Actualizar(int id, Producto producto)
    {
        var actual = _context.Productos.Find(id);
        if(actual == null)
            return false;

        actual.Nombre = producto.Nombre;
        actual.Descripcion = producto.Descripcion;
        actual.Precio = producto.Precio;
        actual.Stock = producto.Stock;
        actual.ImagenUrl = producto.ImagenUrl;
        actual.CategoriaId = producto.CategoriaId;
        actual.Activo = producto.Activo;
        actual.FechaAlta = producto.FechaAlta;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var productoEncontrado = _context.Productos.Find(id);
        if(productoEncontrado == null)
            return false;

        _context.Productos.Remove(productoEncontrado);
        _context.SaveChanges();
        return true;
    }
}
