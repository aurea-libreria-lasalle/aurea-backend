using AureaApi.DTOs.Categorias;
using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

// Errores de negocio (los traduce BusinessExceptionFilter):
// ArgumentException → 400, KeyNotFoundException → 404, InvalidOperationException → 409
public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaDto>> ObtenerTodasAsync(bool incluirInactivas = false, CancellationToken ct = default)
    {
        var categorias = await _repository.ObtenerTodasAsync(incluirInactivas, ct);
        return categorias.Select(ADto).ToList();
    }

    public async Task<CategoriaDto?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var categoria = await _repository.ObtenerPorIdAsync(id, ct);
        return categoria == null ? null : ADto(categoria);
    }

    public async Task<CategoriaDto> CrearAsync(CrearCategoriaDto dto, CancellationToken ct = default)
    {
        var nombre = Validar(dto.Nombre);

        if(await _repository.ExisteNombreAsync(nombre, null, ct))
            throw new InvalidOperationException($"Ya existe una categoría llamada \"{nombre}\".");

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = dto.Descripcion.Trim(),
            Activa = true
        };

        await _repository.AgregarAsync(categoria, ct);
        await _repository.GuardarCambiosAsync(ct);
        return ADto(categoria);
    }

    public async Task<CategoriaDto> ActualizarAsync(int id, ActualizarCategoriaDto dto, CancellationToken ct = default)
    {
        var categoria = await _repository.ObtenerPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"No se encontró la categoría con Id {id}.");

        var nombre = Validar(dto.Nombre);

        if(await _repository.ExisteNombreAsync(nombre, id, ct))
            throw new InvalidOperationException($"Ya existe una categoría llamada \"{nombre}\".");

        categoria.Nombre = nombre;
        categoria.Descripcion = dto.Descripcion.Trim();
        categoria.Activa = dto.Activa;

        await _repository.GuardarCambiosAsync(ct);
        return ADto(categoria);
    }

    // No se borra: se desactiva para no romper los productos que la usan
    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var categoria = await _repository.ObtenerPorIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"No se encontró la categoría con Id {id}.");

        categoria.Activa = false;
        await _repository.GuardarCambiosAsync(ct);
    }

    private static string Validar(string nombre)
    {
        if(string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría es obligatorio.");

        return nombre.Trim();
    }

    private static CategoriaDto ADto(Categoria categoria) => new()
    {
        Id = categoria.Id,
        Nombre = categoria.Nombre,
        Descripcion = categoria.Descripcion,
        Activa = categoria.Activa
    };
}
