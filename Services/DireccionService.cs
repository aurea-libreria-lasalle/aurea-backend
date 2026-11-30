using AureaApi.DTOs.Direcciones;
using AureaApi.Models;
using AureaApi.Repositories;

namespace AureaApi.Services;

// Errores de negocio (los traduce BusinessExceptionFilter):
// ArgumentException → 400, KeyNotFoundException → 404, InvalidOperationException → 409
public class DireccionService : IDireccionService
{
    private readonly IDireccionRepository _repository;

    public DireccionService(IDireccionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DireccionDto>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        var direcciones = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);
        return direcciones.Select(ADto).ToList();
    }

    public async Task<DireccionDto?> ObtenerPorIdAsync(int usuarioId, int id, CancellationToken ct = default)
    {
        var direccion = await _repository.ObtenerPorIdAsync(usuarioId, id, ct);
        return direccion == null ? null : ADto(direccion);
    }

    public async Task<DireccionDto> CrearAsync(int usuarioId, CrearDireccionDto dto, CancellationToken ct = default)
    {
        Validar(dto);

        var existentes = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);

        // La primera dirección del usuario siempre queda como predeterminada
        var predeterminada = dto.Predeterminada || existentes.Count == 0;
        if(predeterminada)
            await QuitarPredeterminadaAsync(existentes, null, ct);

        var direccion = new Direccion { UsuarioId = usuarioId };
        CopiarDatos(dto, direccion);
        direccion.Predeterminada = predeterminada;

        await _repository.AgregarAsync(direccion, ct);
        await _repository.GuardarCambiosAsync(ct);
        return ADto(direccion);
    }

    public async Task<DireccionDto> ActualizarAsync(int usuarioId, int id, ActualizarDireccionDto dto, CancellationToken ct = default)
    {
        // Si la dirección es de otro usuario, se responde igual que si no existiera
        var direccion = await _repository.ObtenerPorIdAsync(usuarioId, id, ct)
            ?? throw new KeyNotFoundException($"No se encontró la dirección con Id {id}.");

        Validar(dto);

        if(dto.Predeterminada && !direccion.Predeterminada)
        {
            var existentes = await _repository.ObtenerPorUsuarioAsync(usuarioId, ct);
            await QuitarPredeterminadaAsync(existentes, id, ct);
        }

        // UsuarioId no se cambia: una dirección no pasa de un usuario a otro
        CopiarDatos(dto, direccion);
        direccion.Predeterminada = dto.Predeterminada;

        await _repository.GuardarCambiosAsync(ct);
        return ADto(direccion);
    }

    public async Task EliminarAsync(int usuarioId, int id, CancellationToken ct = default)
    {
        var direccion = await _repository.ObtenerPorIdAsync(usuarioId, id, ct)
            ?? throw new KeyNotFoundException($"No se encontró la dirección con Id {id}.");

        // Los pedidos guardan a qué dirección se enviaron; borrarla rompería ese historial
        if(await _repository.TienePedidosAsync(id, ct))
            throw new InvalidOperationException("No se puede eliminar una dirección que ya se usó en un pedido.");

        _repository.Eliminar(direccion);
        await _repository.GuardarCambiosAsync(ct);
    }

    // La base solo permite una predeterminada por usuario (índice único filtrado),
    // así que primero se guarda el cambio de la anterior y después se marca la nueva
    private async Task QuitarPredeterminadaAsync(List<Direccion> direcciones, int? excepto, CancellationToken ct)
    {
        var anteriores = direcciones.Where(d => d.Predeterminada && d.Id != excepto).ToList();
        if(anteriores.Count == 0)
            return;

        foreach(var anterior in anteriores)
            anterior.Predeterminada = false;

        await _repository.GuardarCambiosAsync(ct);
    }

    private static void Validar(CrearDireccionDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Calle))
            throw new ArgumentException("La calle es obligatoria.");

        if(string.IsNullOrWhiteSpace(dto.NumeroExterior))
            throw new ArgumentException("El número exterior es obligatorio.");

        if(string.IsNullOrWhiteSpace(dto.Colonia))
            throw new ArgumentException("La colonia es obligatoria.");

        if(string.IsNullOrWhiteSpace(dto.Ciudad))
            throw new ArgumentException("La ciudad es obligatoria.");

        if(string.IsNullOrWhiteSpace(dto.Estado))
            throw new ArgumentException("El estado es obligatorio.");

        if(dto.CodigoPostal.Length != 5 || !dto.CodigoPostal.All(char.IsDigit))
            throw new ArgumentException("El código postal debe tener exactamente 5 dígitos.");
    }

    private static void CopiarDatos(CrearDireccionDto dto, Direccion direccion)
    {
        direccion.Calle = dto.Calle.Trim();
        direccion.NumeroExterior = dto.NumeroExterior.Trim();
        direccion.NumeroInterior = dto.NumeroInterior.Trim();
        direccion.Colonia = dto.Colonia.Trim();
        direccion.Ciudad = dto.Ciudad.Trim();
        direccion.Estado = dto.Estado.Trim();
        direccion.CodigoPostal = dto.CodigoPostal.Trim();
        direccion.Referencias = dto.Referencias.Trim();
    }

    private static DireccionDto ADto(Direccion direccion) => new()
    {
        Id = direccion.Id,
        Calle = direccion.Calle,
        NumeroExterior = direccion.NumeroExterior,
        NumeroInterior = direccion.NumeroInterior,
        Colonia = direccion.Colonia,
        Ciudad = direccion.Ciudad,
        Estado = direccion.Estado,
        CodigoPostal = direccion.CodigoPostal,
        Referencias = direccion.Referencias,
        Predeterminada = direccion.Predeterminada
    };
}
