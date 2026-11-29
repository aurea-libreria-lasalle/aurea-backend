using System.ComponentModel.DataAnnotations;

namespace AureaApi.DTOs.Carrito;

/// <summary>
/// Renglón individual dentro del carrito del usuario.
/// </summary>
public class CarritoItemDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}

/// <summary>
/// Estado completo del carrito con importes calculados en servidor.
/// </summary>
public class CarritoDto
{
    public List<CarritoItemDto> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal CostoEnvio { get; set; }
    public decimal Total { get; set; }
}

/// <summary>
/// Datos para agregar un libro al carrito.
/// </summary>
public class AgregarCarritoItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El producto no es válido.")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; }
}

/// <summary>
/// Datos para modificar la cantidad de un renglón del carrito.
/// </summary>
public class ActualizarCarritoItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Cantidad { get; set; }
}
