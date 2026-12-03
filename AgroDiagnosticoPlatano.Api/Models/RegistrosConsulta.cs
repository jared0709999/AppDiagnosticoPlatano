namespace AgroDiagnosticoPlatano.Api.Models;

// Proyecciones de solo lectura: no representan formularios ni modelos entrenados.
// Se mapean solo las columnas necesarias de las tablas existentes.
public class ImagenConsulta
{
    public int IdImagen { get; set; }
    public int IdPlantacion { get; set; }
    public string? PartePlanta { get; set; }
}

public class DiagnosticoConsulta
{
    public int IdDiagnostico { get; set; }
    public int IdImagen { get; set; }
    public int IdModelo { get; set; }
    public DateTime FechaDiagnostico { get; set; }
    public string EstadoDiagnostico { get; set; } = "";
}

public class DetalleConsulta
{
    public int IdDiagnostico { get; set; }
    public int IdCategoria { get; set; }
    public decimal Confianza { get; set; }
    public bool EsPrediccionPrincipal { get; set; }
}

public class CategoriaConsulta
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = "";
}
