using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;

    public UsuarioService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    private static void Validar(Usuario usuario)
    {
        if(string.IsNullOrWhiteSpace(usuario.Nombre))
            throw new ArgumentException("Nombre obligatorio");

        if(string.IsNullOrWhiteSpace(usuario.Apellidos))
            throw new ArgumentException("Apellidos obligatorios");

        if(string.IsNullOrWhiteSpace(usuario.Email) || !usuario.Email.Contains('@'))
            throw new ArgumentException("Email no válido");

        if(string.IsNullOrWhiteSpace(usuario.Rol))
            throw new ArgumentException("Rol obligatorio");
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Usuario? ObtenerPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    public Usuario Agregar(Usuario nuevo)
    {
        Validar(nuevo);
        nuevo.Email = nuevo.Email.Trim().ToLower(); // Normalizar el correo
        nuevo.FechaRegistro = DateOnly.FromDateTime(DateTime.UtcNow);
        return _repository.Agregar(nuevo);
    }

    public bool Actualizar(int id, Usuario actualizado)
    {
        Validar(actualizado);

        var actual = _repository.ObtenerPorId(id);
        if(actual == null)
            return false;

        // Campos que no se cambian al actualizar: se conservan los guardados
        actualizado.Email = actualizado.Email.Trim().ToLower();
        actualizado.PasswordHash = actual.PasswordHash;
        actualizado.FechaRegistro = actual.FechaRegistro;

        return _repository.Actualizar(id, actualizado);
    }

    public bool Eliminar(int id)
    {
        var usuario = _repository.ObtenerPorId(id);

        if(usuario == null)
            return false;

        return _repository.Eliminar(id);
    }
}
