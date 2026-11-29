using AureaApi.Data;
using AureaApi.Models;

namespace AureaApi.Repositories;

public class UsuarioSQLRepository : IUsuarioRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public UsuarioSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Usuario> ObtenerTodos()
    {
        return _context.Usuarios.ToList();
    }

    public Usuario? ObtenerPorId(int id)
    {
        return _context.Usuarios.Find(id);
    }

    public Usuario Agregar(Usuario usuario)
    {
        usuario.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente

        _context.Usuarios.Add(usuario);
        _context.SaveChanges();

        return usuario;
    }

    public bool Actualizar(int id, Usuario usuario)
    {
        var actual = _context.Usuarios.Find(id);
        if(actual == null)
            return false;

        actual.Nombre = usuario.Nombre;
        actual.Apellidos = usuario.Apellidos;
        actual.Email = usuario.Email;
        actual.PasswordHash = usuario.PasswordHash;
        actual.Telefono = usuario.Telefono;
        actual.Rol = usuario.Rol;
        actual.FechaRegistro = usuario.FechaRegistro;
        actual.Activo = usuario.Activo;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var usuarioEncontrado = _context.Usuarios.Find(id);
        if(usuarioEncontrado == null)
            return false;

        _context.Usuarios.Remove(usuarioEncontrado);
        _context.SaveChanges();
        return true;
    }
}
