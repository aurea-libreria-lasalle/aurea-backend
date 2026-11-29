using System.ComponentModel.DataAnnotations;

namespace AureaApi.DTOs.Categorias;

/// <summary>
/// Representación pública de una categoría de libros.
/// </summary>
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activa { get; set; }
}

/// <summary>
/// Datos de entrada para crear una categoría.
/// </summary>
public class CrearCategoriaDto
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;
}

/// <summary>
/// Datos de entrada para actualizar una categoría existente.
/// </summary>
public class ActualizarCategoriaDto : CrearCategoriaDto
{
    public bool Activa { get; set; } = true;
}
