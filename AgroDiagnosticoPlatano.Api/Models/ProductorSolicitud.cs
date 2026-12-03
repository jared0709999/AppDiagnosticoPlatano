using System.ComponentModel.DataAnnotations;

namespace AgroDiagnosticoPlatano.Api.Models;

// Solo los campos que el cliente puede capturar. El ID lo asigna SQL Server.
public class ProductorSolicitud
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [StringLength(20, ErrorMessage = "El telefono admite hasta 20 caracteres.")]
    [RegularExpression(@"^\s*(?:[0-9]{10})?\s*$", ErrorMessage = "Captura 10 digitos o deja el telefono vacio.")]
    public string? Telefono { get; set; }

    [StringLength(150, ErrorMessage = "La direccion admite hasta 150 caracteres.")]
    public string? Direccion { get; set; }
}
