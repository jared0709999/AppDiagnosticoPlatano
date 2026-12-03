namespace AgroDiagnosticoPlatano.Api.Models;

public class Plantacion
{
    public int IdPlantacion { get; set; }
    public int IdProductor { get; set; }
    public string Ubicacion { get; set; } = "";
    public decimal Superficie { get; set; }
    public DateOnly FechaRegistro { get; set; }
}
