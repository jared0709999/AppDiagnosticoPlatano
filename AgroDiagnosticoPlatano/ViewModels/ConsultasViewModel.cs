using System.Collections.ObjectModel;
using System.ComponentModel;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.Services;
using Microsoft.Maui.ApplicationModel;

namespace AgroDiagnosticoPlatano.ViewModels;

public class ConsultasViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<ResumenProductor> Superficies { get; } = new();
    public ObservableCollection<PlantacionMuestra> Plantaciones { get; } = new();
    public ObservableCollection<DiagnosticoMuestra> Diagnosticos { get; } = new();
    public int TotalProductores { get; private set; }
    public int TotalPlantaciones { get; private set; }
    public int TotalAsociados { get; private set; }
    public int TotalDiagnosticos { get; private set; }
    public string SuperficieTotal { get; private set; } = "0 ha";
    public async Task ActualizarAsync(CancellationToken ct, IProgress<double> progreso)
    {
        var resumen = await AgroApi.ObtenerAsync<ResumenApi>("api/consultas/resumen", ct); progreso.Report(1.0/3);
        var plantas = await PlantacionesViewModel.ConsultarAsync(ct); progreso.Report(2.0/3);
        var diagnosticos = await AgroApi.ObtenerAsync<List<DiagnosticoApi>>("api/consultas/diagnosticos-plantaciones", ct); ct.ThrowIfCancellationRequested();
        await MainThread.InvokeOnMainThreadAsync(() => {
            ct.ThrowIfCancellationRequested();
            TotalProductores = resumen.TotalProductores; TotalPlantaciones = resumen.TotalPlantaciones;
            TotalAsociados = resumen.TotalAsociados; TotalDiagnosticos = resumen.TotalDiagnosticos; SuperficieTotal = $"{resumen.SuperficieTotal:G29} ha";
            Superficies.Clear(); foreach (var item in resumen.Superficies) Superficies.Add(item);
            Plantaciones.Clear(); foreach (var item in plantas) Plantaciones.Add(item);
            Diagnosticos.Clear(); foreach (var item in diagnosticos) Diagnosticos.Add(item.Presentar());
            foreach (var propiedad in new[] { nameof(TotalProductores), nameof(TotalPlantaciones), nameof(TotalAsociados), nameof(TotalDiagnosticos), nameof(SuperficieTotal) })
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        });
        progreso.Report(1);
    }
}
