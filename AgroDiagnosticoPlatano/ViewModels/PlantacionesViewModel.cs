using System.Collections.ObjectModel;
using System.Globalization;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.Services;

namespace AgroDiagnosticoPlatano.ViewModels;

public class PlantacionesViewModel
{
    private List<PlantacionMuestra> registros = new();
    public ObservableCollection<PlantacionMuestra> Plantaciones { get; } = new();
    public int Total => registros.Count;
    public int TotalProductores => registros.Select(p => p.IdProductor).Distinct().Count();
    public static Task<List<PlantacionMuestra>> ConsultarAsync(CancellationToken ct, int? id = null) =>
        AgroApi.ObtenerAsync<List<PlantacionMuestra>>("api/consultas/productores-plantaciones" + (id.HasValue ? $"?idProductor={id}" : ""), ct);
    public async Task CargarAsync(CancellationToken ct) { registros = await ConsultarAsync(ct); }
    public void Filtrar(string texto, int idProductor)
    {
        Plantaciones.Clear();
        var comparador = CultureInfo.GetCultureInfo("es-MX").CompareInfo;
        foreach (var plantacion in registros)
            if ((idProductor == 0 || plantacion.IdProductor == idProductor) &&
                comparador.IndexOf(plantacion.Ubicacion + " " + plantacion.NombreProductor, texto.Trim(), CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0)
                Plantaciones.Add(plantacion);
    }
    public Task GuardarAsync(int id, int idProductor, string ubicacion, decimal superficie, CancellationToken ct) =>
        AgroApi.GuardarAsync("api/plantaciones", id, new { idProductor, ubicacion, superficie }, ct);
    public Task EliminarAsync(int id, CancellationToken ct) => AgroApi.EliminarAsync("api/plantaciones", id, ct);
}
