namespace AgroDiagnosticoPlatano.Models;

// Contrato JSON devuelto por POST api/ia/clasificar (V0.5.03.01).
public class ResultadoFoliarApi
{
    public string VersionModelo { get; set; } = "";
    public bool Aceptado { get; set; }
    public string Categoria { get; set; } = "";
    public double PuntajeMaximo { get; set; }
    public double Margen { get; set; }
    public List<PuntajeFoliarApi> Puntajes { get; set; } = new();
    public string EstadoModelo { get; set; } = "";
    public double Umbral { get; set; }
    public double MargenMinimo { get; set; }
}

public class PuntajeFoliarApi
{
    public string Categoria { get; set; } = "";
    public double Puntaje { get; set; }
}
