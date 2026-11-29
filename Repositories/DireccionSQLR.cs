using AureaApi.Data;
using AureaApi.Models;

namespace AureaApi.Repositories;

public class DireccionSQLRepository : IDireccionRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public DireccionSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Direccion> ObtenerTodos()
    {
        return _context.Direcciones.ToList();
    }

    public Direccion? ObtenerPorId(int id)
    {
        return _context.Direcciones.Find(id);
    }

    public Direccion Agregar(Direccion direccion)
    {
        direccion.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente

        _context.Direcciones.Add(direccion);
        _context.SaveChanges();

        return direccion;
    }

    public bool Actualizar(int id, Direccion direccion)
    {
        var actual = _context.Direcciones.Find(id);
        if(actual == null)
            return false;

        actual.UsuarioId = direccion.UsuarioId;
        actual.Calle = direccion.Calle;
        actual.NumeroExterior = direccion.NumeroExterior;
        actual.NumeroInterior = direccion.NumeroInterior;
        actual.Colonia = direccion.Colonia;
        actual.Ciudad = direccion.Ciudad;
        actual.Estado = direccion.Estado;
        actual.CodigoPostal = direccion.CodigoPostal;
        actual.Referencias = direccion.Referencias;
        actual.Predeterminada = direccion.Predeterminada;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var direccionEncontrado = _context.Direcciones.Find(id);
        if(direccionEncontrado == null)
            return false;

        _context.Direcciones.Remove(direccionEncontrado);
        _context.SaveChanges();
        return true;
    }
}
