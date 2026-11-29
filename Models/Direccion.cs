namespace AureaApi.Models;

public class Direccion
{
    public int Id{ get; set; }
    public int UsuarioId{ get; set; }
    public string Calle{ get; set; } = "";
    public int NumExterior{ get; set; }
    public string NumInterior{ get; set; } = "";
    public string Colonia{ get; set; } = "";
    public string Ciudad{ get; set; } = "";
    public string Estado{ get; set; } = "";
    public string CodigoPostal{ get; set; } = "";
    public string Referencias{ get; set; } = "";
    public bool Predeterminada{ get; set; }
    
}