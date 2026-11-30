using AureaApi.Models;

namespace AureaApi.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ObtenerTodasAsync(bool incluirInactivas, CancellationToken ct = default);
    Task<Categoria?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null, CancellationToken ct = default);
    Task AgregarAsync(Categoria categoria, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}
