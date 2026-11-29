using AureaApi.Data;
using AureaApi.Models;

namespace AureaApi.Repositories;

public class CarritoSQLRepository : ICarritoRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public CarritoSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Carrito> ObtenerTodos()
    {
        return _context.Carritos.ToList();
    }

    public Carrito? ObtenerPorId(int id)
    {
        return _context.Carritos.Find(id);
    }

    public Carrito Agregar(Carrito carrito)
    {
        carrito.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente

        _context.Carritos.Add(carrito);
        _context.SaveChanges();

        return carrito;
    }

    public bool Actualizar(int id, Carrito carrito)
    {
        var actual = _context.Carritos.Find(id);
        if(actual == null)
            return false;

        actual.UsuarioId = carrito.UsuarioId;
        actual.FechaActualizacion = carrito.FechaActualizacion;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var carritoEncontrado = _context.Carritos.Find(id);
        if(carritoEncontrado == null)
            return false;

        _context.Carritos.Remove(carritoEncontrado);
        _context.SaveChanges();
        return true;
    }
}
