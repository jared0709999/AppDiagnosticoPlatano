using System.ComponentModel.DataAnnotations;

namespace AgroDiagnosticoPlatano.Api.Models;

// El ID y la fecha de registro son administrados por SQL Server.
public class PlantacionSolicitud : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un productor valido.")]
    public int IdProductor { get; set; }

    [Required(ErrorMessage = "La ubicacion es obligatoria.")]
    [StringLength(150, ErrorMessage = "La ubicacion admite hasta 150 caracteres.")]
    public string Ubicacion { get; set; } = "";

    public decimal Superficie { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // decimal(10,2): ocho digitos enteros y dos decimales.
        if (Superficie <= 0 || Superficie > 99999999.99m ||
            decimal.Round(Superficie, 2) != Superficie)
        {
            yield return new ValidationResult(
                "La superficie debe ser positiva, hasta 99999999.99 y con maximo dos decimales.",
                new[] { nameof(Superficie) });
        }
    }
}
