namespace AgroDiagnosticoPlatano.Models;

// Modelo de presentacion de diagnosticos consultados en la API.
public class DiagnosticoMuestra
{
    public int Id { get; set; }
    public string Afeccion { get; set; } = "";
    public string Plantacion { get; set; } = "";
    public string Parte { get; set; } = "";
    public string Fecha { get; set; } = "";
    public string Sintomas { get; set; } = "";
}
