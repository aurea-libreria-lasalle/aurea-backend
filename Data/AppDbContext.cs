using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Direccion> Direcciones { get; set; }
    public DbSet<Carrito> Carritos { get; set; }
    public DbSet<DetalleCarrito> DetallesCarrito { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<DetallePedido> DetallesPedido { get; set; }

    // Todos los decimal (dinero) se guardan como decimal(10,2) en SQL Server
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(10, 2);
    }
}
