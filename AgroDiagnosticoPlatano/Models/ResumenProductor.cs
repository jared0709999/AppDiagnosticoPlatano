namespace AgroDiagnosticoPlatano.Models;

// Modelo de presentación; no es una tabla SQL.
public class ResumenProductor
{
    public string Nombre { get; set; } = "";
    public decimal Superficie { get; set; }
    public int Cantidad { get; set; }
    public double Proporcion { get; set; }
    public string SuperficieTexto => $"{Superficie:G29} ha · {Cantidad} plantaciones";
}
