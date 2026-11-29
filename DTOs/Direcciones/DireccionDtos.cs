using System.ComponentModel.DataAnnotations;

namespace AureaApi.DTOs.Direcciones;

/// <summary>
/// Representación de una dirección de envío del usuario.
/// </summary>
public class DireccionDto
{
    public int Id { get; set; }
    public string Calle { get; set; } = string.Empty;
    public string NumeroExterior { get; set; } = string.Empty;
    public string NumeroInterior { get; set; } = string.Empty;
    public string Colonia { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Referencias { get; set; } = string.Empty;
    public bool Predeterminada { get; set; }
}

/// <summary>
/// Datos de entrada para crear una dirección de envío.
/// </summary>
public class CrearDireccionDto
{
    [Required(ErrorMessage = "La calle es obligatoria.")]
    [MaxLength(150)]
    public string Calle { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número exterior es obligatorio.")]
    [MaxLength(20)]
    public string NumeroExterior { get; set; } = string.Empty;

    [MaxLength(20)]
    public string NumeroInterior { get; set; } = string.Empty;

    [Required(ErrorMessage = "La colonia es obligatoria.")]
    [MaxLength(120)]
    public string Colonia { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [MaxLength(100)]
    public string Ciudad { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [MaxLength(100)]
    public string Estado { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código postal es obligatorio.")]
    [RegularExpression(@"^\d{5}$", ErrorMessage = "El código postal debe tener exactamente 5 dígitos.")]
    public string CodigoPostal { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Referencias { get; set; } = string.Empty;

    public bool Predeterminada { get; set; }
}

/// <summary>
/// Datos de entrada para actualizar una dirección de envío existente.
/// </summary>
public class ActualizarDireccionDto : CrearDireccionDto
{
}
