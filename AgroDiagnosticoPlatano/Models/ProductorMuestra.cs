using AgroDiagnosticoPlatano.Interfaces;

namespace AgroDiagnosticoPlatano.Models;

// Modelo de presentacion de datos recibidos por la API.
public class ProductorMuestra : IBuscable
{
    public int IdProductor { get; set; }
    public string Nombre { get; set; } = "";
    public string? Telefono { get; set; } = "";
    public string? Direccion { get; set; } = "";
    public string Iniciales => string.Concat(Nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => char.ToUpper(p[0])));

    public string ObtenerTextoBusqueda() => Nombre + " " + Telefono + " " + Direccion;
}
