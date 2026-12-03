using System.Collections.ObjectModel;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.Services;

namespace AgroDiagnosticoPlatano.ViewModels;

public class HistorialViewModel
{
    private List<DiagnosticoMuestra> registros = new();
    public ObservableCollection<DiagnosticoMuestra> Registros { get; } = new();
    public async Task CargarAsync(CancellationToken ct) => registros = (await AgroApi.ObtenerAsync<List<DiagnosticoApi>>("api/consultas/diagnosticos-plantaciones", ct)).Select(r => r.Presentar()).ToList();
    public void Filtrar(string texto, string parte)
    {
        Registros.Clear();
        foreach (var registro in registros)
            if ((registro.Afeccion.Contains(texto, StringComparison.OrdinalIgnoreCase) || registro.Plantacion.Contains(texto, StringComparison.OrdinalIgnoreCase)) &&
                (parte == "Todas" || registro.Parte.Equals(parte, StringComparison.OrdinalIgnoreCase))) Registros.Add(registro);
    }
}
