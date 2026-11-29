using AureaApi.Data;
using AureaApi.Models;

namespace AureaApi.Repositories;

public class CategoriaSQLRepository : ICategoriaRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public CategoriaSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Categoria> ObtenerTodos()
    {
        return _context.Categorias.ToList();
    }

    public Categoria? ObtenerPorId(int id)
    {
        return _context.Categorias.Find(id);
    }

    public Categoria Agregar(Categoria categoria)
    {
        categoria.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente

        _context.Categorias.Add(categoria);
        _context.SaveChanges();

        return categoria;
    }

    public bool Actualizar(int id, Categoria categoria)
    {
        var actual = _context.Categorias.Find(id);
        if(actual == null)
            return false;

        actual.Nombre = categoria.Nombre;
        actual.Descripcion = categoria.Descripcion;
        actual.Activa = categoria.Activa;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var categoriaEncontrado = _context.Categorias.Find(id);
        if(categoriaEncontrado == null)
            return false;

        _context.Categorias.Remove(categoriaEncontrado);
        _context.SaveChanges();
        return true;
    }
}
