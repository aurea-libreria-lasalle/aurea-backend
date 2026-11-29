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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Usuario>(usuario =>
        {
            usuario.HasIndex(x => x.Email).IsUnique();
            usuario.Property(x => x.Rol).HasConversion<string>().HasDefaultValue(Rol.Cliente);
        });

        builder.Entity<Categoria>().HasMany<Producto>()
            .WithOne().HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Usuario>().HasMany<Direccion>()
            .WithOne().HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Direccion>().HasIndex(x => x.UsuarioId)
            .IsUnique().HasFilter("[Predeterminada] = 1");

        builder.Entity<Usuario>().HasOne<Carrito>()
            .WithOne().HasForeignKey<Carrito>(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Carrito>().HasMany<DetalleCarrito>()
            .WithOne().HasForeignKey(x => x.CarritoId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<DetalleCarrito>().HasIndex(x => new { x.CarritoId, x.ProductoId })
            .IsUnique();
        builder.Entity<Producto>().HasMany<DetalleCarrito>()
            .WithOne().HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Usuario>().HasMany<Pedido>()
            .WithOne().HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Direccion>().HasMany<Pedido>()
            .WithOne().HasForeignKey(x => x.DireccionId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Pedido>(pedido =>
        {
            pedido.HasIndex(x => x.Folio).IsUnique();
            pedido.Property(x => x.MetodoPago).HasConversion<string>();
            pedido.Property(x => x.Estado).HasConversion<string>();
            pedido.HasMany<DetallePedido>().WithOne()
                .HasForeignKey(x => x.PedidoId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Producto>().HasMany<DetallePedido>()
            .WithOne().HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        DatosIniciales.Agregar(builder);
    }
}
