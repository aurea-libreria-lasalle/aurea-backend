using AureaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AureaApi.Data;

public static class DatosIniciales
{
    public static void Agregar(ModelBuilder builder)
    {
        var fecha = new DateOnly(2026, 11, 29);

        builder.Entity<Usuario>().HasData(new Usuario
        {
            Id = 1,
            Nombre = "Administrador",
            Apellidos = "Áurea",
            Email = "admin@aurea.local",
            PasswordHash = "AQAAAAIAAYagAAAAEHJMKiDbgRTmN4BKsFsrrv5cLzGXeh+vsKLe4lHHOL65U/tqkQvlrD1Rv8oDVgTGkw==",
            Rol = Rol.Administrador,
            FechaRegistro = fecha,
            Activo = true
        });

        builder.Entity<Categoria>().HasData(
            new Categoria
            {
                Id = 1, Nombre = "Novela clásica",
                Descripcion = "Clásicos de la literatura", Activa = true
            },
            new Categoria
            {
                Id = 2, Nombre = "Aventura",
                Descripcion = "Viajes y grandes relatos", Activa = true
            },
            new Categoria
            {
                Id = 3, Nombre = "Terror gótico",
                Descripcion = "Historias de misterio y terror", Activa = true
            }
        );

        builder.Entity<Producto>().HasData(
            new Producto
            {
                Id = 1, Nombre = "Don Quijote de la Mancha",
                Descripcion = "Un hidalgo sale a recorrer La Mancha junto a Sancho Panza.",
                Precio = 459, Stock = 3, ImagenUrl = "/libros/don_q.jpg",
                CategoriaId = 1, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 2, Nombre = "Jane Eyre",
                Descripcion = "La historia de una joven institutriz de espíritu libre en Thornfield Hall.",
                Precio = 329, Stock = 8, ImagenUrl = "/libros/jane.jpg",
                CategoriaId = 1, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 3, Nombre = "La Odisea",
                Descripcion = "El largo regreso de Odiseo a Ítaca.",
                Precio = 289, Stock = 4, ImagenUrl = "/libros/odisea.jpg",
                CategoriaId = 2, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 4, Nombre = "El retrato de Dorian Gray",
                Descripcion = "Un joven conserva su belleza mientras un retrato oculto envejece por él.",
                Precio = 349, Stock = 7, ImagenUrl = "/libros/dorian.jpg",
                CategoriaId = 3, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 5, Nombre = "Frankenstein",
                Descripcion = "Una novela sobre la creación, la responsabilidad y la soledad.",
                Precio = 259, Stock = 0, ImagenUrl = "/libros/frank.jpg",
                CategoriaId = 3, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 6, Nombre = "El conde de Montecristo",
                Descripcion = "Una historia de traición, paciencia y venganza.",
                Precio = 529, Stock = 6, ImagenUrl = "/libros/conde.jpg",
                CategoriaId = 2, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 7, Nombre = "Crimen y castigo",
                Descripcion = "Un viaje por la culpa, la conciencia y la redención.",
                Precio = 399, Stock = 9, ImagenUrl = "/libros/crimen.jpg",
                CategoriaId = 1, Activo = true, FechaAlta = fecha
            },
            new Producto
            {
                Id = 8, Nombre = "Drácula",
                Descripcion = "La novela gótica que dio forma al mito del vampiro.",
                Precio = 279, Stock = 5, ImagenUrl = "/libros/dracula.jpg",
                CategoriaId = 3, Activo = true, FechaAlta = fecha
            }
        );
    }
}
