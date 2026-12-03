namespace AgroDiagnosticoPlatano.Models;

// Modelo de presentacion del JOIN de plantaciones.
public class PlantacionMuestra
{
    public int IdPlantacion { get; set; }
    public int IdProductor { get; set; }
    public string Ubicacion { get; set; } = "";
    public decimal Superficie { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string NombreProductor { get; set; } = "";
    public string FechaTexto => FechaRegistro.ToString("dd/MM/yyyy");
    public string SuperficieTexto => $"{Superficie:G29} ha";
}
