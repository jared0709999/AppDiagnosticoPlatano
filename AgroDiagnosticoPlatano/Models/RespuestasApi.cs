namespace AgroDiagnosticoPlatano.Models;

public class ResumenApi
{
    public int TotalProductores { get; set; }
    public int TotalPlantaciones { get; set; }
    public int TotalAsociados { get; set; }
    public int TotalDiagnosticos { get; set; }
    public decimal SuperficieTotal { get; set; }
    public List<ResumenProductor> Superficies { get; set; } = new();
}
public class DiagnosticoApi
{
    public int IdDiagnostico { get; set; }
    public string Ubicacion { get; set; } = "";
    public string? PartePlanta { get; set; }
    public DateTime FechaDiagnostico { get; set; }
    public string EstadoDiagnostico { get; set; } = "";
    public string? Afeccion { get; set; }
    public decimal? Confianza { get; set; }
    public DiagnosticoMuestra Presentar() => new() { Id = IdDiagnostico, Plantacion = Ubicacion,
        Parte = PartePlanta ?? "Sin especificar", Fecha = FechaDiagnostico.ToString("dd/MM/yyyy"),
        Afeccion = Afeccion ?? "Sin predicción", Sintomas = $"Estado: {EstadoDiagnostico}. " +
            (Confianza.HasValue ? $"Confianza registrada: {Confianza:G29}%" : "Sin confianza registrada.") };
}
public class EvidenciaGuardada { public int IdImagen { get; set; } public string Estado { get; set; } = ""; }
