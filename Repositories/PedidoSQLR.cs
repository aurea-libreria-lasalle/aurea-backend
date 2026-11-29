using AureaApi.Data;
using AureaApi.Models;

namespace AureaApi.Repositories;

public class PedidoSQLRepository : IPedidoRepository
{
    private readonly AppDbContext _context; // Propiedad privada empieza con un guion bajo

    public PedidoSQLRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Pedido> ObtenerTodos()
    {
        return _context.Pedidos.ToList();
    }

    public Pedido? ObtenerPorId(int id)
    {
        return _context.Pedidos.Find(id);
    }

    public Pedido Agregar(Pedido pedido)
    {
        pedido.Id = 0; // Asegurarse de que el Id sea 0 para que se genere automáticamente

        _context.Pedidos.Add(pedido);
        _context.SaveChanges();

        return pedido;
    }

    public bool Actualizar(int id, Pedido pedido)
    {
        var actual = _context.Pedidos.Find(id);
        if(actual == null)
            return false;

        actual.Nombre = pedido.Nombre;
        actual.Folio = pedido.Folio;
        actual.UsuarioId = pedido.UsuarioId;
        actual.DireccionId = pedido.DireccionId;
        actual.Fecha = pedido.Fecha;
        actual.Subtotal = pedido.Subtotal;
        actual.CostoEnvio = pedido.CostoEnvio;
        actual.Total = pedido.Total;
        actual.MetodoPago = pedido.MetodoPago;
        actual.Estado = pedido.Estado;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var pedidoEncontrado = _context.Pedidos.Find(id);
        if(pedidoEncontrado == null)
            return false;

        _context.Pedidos.Remove(pedidoEncontrado);
        _context.SaveChanges();
        return true;
    }
}
