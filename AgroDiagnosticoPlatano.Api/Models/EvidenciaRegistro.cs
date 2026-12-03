namespace AgroDiagnosticoPlatano.Api.Models;

public class EvidenciaRegistro
{
    public int IdImagen { get; set; }
    public int IdPlantacion { get; set; }
    public string RutaImagen { get; set; } = "";
    public DateTime FechaCaptura { get; set; }
    public string? PartePlanta { get; set; }
    public string? ConjuntoDatos { get; set; }
    public string? Descripcion { get; set; }
}
