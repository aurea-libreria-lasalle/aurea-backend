using System.ComponentModel.DataAnnotations;

namespace AureaApi.DTOs.Productos;

/// <summary>
/// Representación pública de un libro del catálogo.
/// </summary>
public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}

/// <summary>
/// Datos de entrada para registrar un nuevo libro.
/// </summary>
public class CrearProductoDto
{
    [Required(ErrorMessage = "El nombre del libro es obligatorio.")]
    [MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del libro es obligatoria.")]
    [MaxLength(2000)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0.01, 9999999.99, ErrorMessage = "El precio debe ser mayor a cero.")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [MaxLength(500)]
    public string ImagenUrl { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
    public int CategoriaId { get; set; }
}

/// <summary>
/// Datos de entrada para actualizar un libro existente.
/// </summary>
public class ActualizarProductoDto : CrearProductoDto
{
    public bool Activo { get; set; } = true;
}
