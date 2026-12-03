
using System.Windows.Input;
using AgroDiagnosticoPlatano.Views;

namespace AgroDiagnosticoPlatano.ViewModels;

public class InicioViewModel
{
    public ICommand DiagnosticoCommand { get; }
    public ICommand HistorialCommand { get; }
    public ICommand EnfermedadesCommand { get; }
    public ICommand ProductoresCommand { get; }
    public ICommand PlantacionesCommand { get; }
    public ICommand ConsultasCommand { get; }
    public ICommand ConfiguracionCommand { get; }

    public InicioViewModel()
    {
        DiagnosticoCommand = new Command(async () =>
            await NavegarAsync(nameof(DiagnosticoPage)));

        HistorialCommand = new Command(async () =>
            await NavegarAsync(nameof(HistorialPage)));

        EnfermedadesCommand = new Command(async () =>
            await NavegarAsync(nameof(EnfermedadesPage)));

        ProductoresCommand = new Command(async () =>
            await NavegarAsync(nameof(ProductoresPage)));

        PlantacionesCommand = new Command(async () =>
            await NavegarAsync(nameof(PlantacionesPage)));

        ConsultasCommand = new Command(async () =>
            await NavegarAsync(nameof(ConsultasPage)));

        ConfiguracionCommand = new Command(async () =>
            await NavegarAsync(nameof(ConfiguracionPage)));
    }

    private async Task NavegarAsync(string pagina)
    {
        await Shell.Current.GoToAsync(pagina);
    }
}
