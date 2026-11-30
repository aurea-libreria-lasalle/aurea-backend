using AureaApi.DTOs.Auth;
using AureaApi.Models;
using AureaApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace AureaApi.Services;

// Errores de negocio (los traduce BusinessExceptionFilter):
// ArgumentException → 400, UnauthorizedAccessException → 401,
// KeyNotFoundException → 404, InvalidOperationException → 409
public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AuthService(IUsuarioRepository repository, ITokenService tokenService, IPasswordHasher<Usuario> passwordHasher)
    {
        _repository = repository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<UsuarioDto> RegistrarAsync(RegistroDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Apellidos, dto.Email, dto.Telefono);

        if(string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
            throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");

        var email = NormalizarEmail(dto.Email);

        // Correo único: la regla vive aquí (409) y el índice único de la base es la garantía final
        if(await _repository.ExisteEmailAsync(email, null, ct))
            throw new InvalidOperationException("Ya existe una cuenta con ese correo.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Apellidos = dto.Apellidos.Trim(),
            Email = email,
            Telefono = dto.Telefono.Trim(),
            Rol = Rol.Cliente, // quien se registra siempre es Cliente; un Administrador no se crea desde aquí
            FechaRegistro = DateOnly.FromDateTime(DateTime.UtcNow),
            Activo = true
        };

        // Nunca se guarda la contraseña: solo su hash (PBKDF2 con sal, lo hace PasswordHasher)
        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.Password);

        await _repository.AgregarAsync(usuario, ct);
        await _repository.GuardarCambiosAsync(ct);
        return ADto(usuario);
    }

    public async Task<LoginRespuestaDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var usuario = await _repository.ObtenerPorEmailAsync(NormalizarEmail(dto.Email), ct);

        // Mismo mensaje si el correo no existe o la contraseña está mal,
        // para no revelar qué correos tienen cuenta
        if(usuario == null || !usuario.Activo)
            throw new UnauthorizedAccessException("Correo o contraseña incorrectos.");

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Password);
        if(resultado == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Correo o contraseña incorrectos.");

        // Si el hash se creó con parámetros viejos, se vuelve a calcular con los actuales
        if(resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.Password);
            await _repository.GuardarCambiosAsync(ct);
        }

        return new LoginRespuestaDto
        {
            Token = _tokenService.GenerarToken(usuario),
            Usuario = ADto(usuario)
        };
    }

    public async Task<UsuarioDto> ObtenerPerfilAsync(int usuarioId, CancellationToken ct = default)
    {
        var usuario = await _repository.ObtenerPorIdAsync(usuarioId, ct)
            ?? throw new KeyNotFoundException("No se encontró el usuario.");

        return ADto(usuario);
    }

    public async Task<UsuarioDto> ActualizarPerfilAsync(int usuarioId, ActualizarPerfilDto dto, CancellationToken ct = default)
    {
        var usuario = await _repository.ObtenerPorIdAsync(usuarioId, ct)
            ?? throw new KeyNotFoundException("No se encontró el usuario.");

        ValidarDatos(dto.Nombre, dto.Apellidos, dto.Email, dto.Telefono);

        var email = NormalizarEmail(dto.Email);
        if(await _repository.ExisteEmailAsync(email, usuarioId, ct))
            throw new InvalidOperationException("Ya existe una cuenta con ese correo.");

        // PasswordHash, Rol, FechaRegistro y Activo no se cambian desde el perfil
        usuario.Nombre = dto.Nombre.Trim();
        usuario.Apellidos = dto.Apellidos.Trim();
        usuario.Email = email;
        usuario.Telefono = dto.Telefono.Trim();

        await _repository.GuardarCambiosAsync(ct);
        return ADto(usuario);
    }

    private static void ValidarDatos(string nombre, string apellidos, string email, string telefono)
    {
        if(string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if(string.IsNullOrWhiteSpace(apellidos))
            throw new ArgumentException("Los apellidos son obligatorios.");

        if(string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("El correo electrónico no es válido.");

        if(string.IsNullOrWhiteSpace(telefono))
            throw new ArgumentException("El teléfono es obligatorio.");
    }

    // "  Ana@Correo.com " y "ana@correo.com" son la misma cuenta
    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();

    // El DTO nunca incluye PasswordHash
    private static UsuarioDto ADto(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nombre = usuario.Nombre,
        Apellidos = usuario.Apellidos,
        Email = usuario.Email,
        Telefono = usuario.Telefono,
        Rol = usuario.Rol.ToString()
    };
}
