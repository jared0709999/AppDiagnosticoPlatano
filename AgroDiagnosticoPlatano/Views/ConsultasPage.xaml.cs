using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class ConsultasPage : ContentPage
{
    private readonly OperacionPagina operacion = new();
    private readonly ConsultasViewModel modelo = new();
    public ConsultasPage()
    {
        InitializeComponent();
        BindingContext = modelo;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await operacion.EjecutarAsync(this, (ct, p) => modelo.ActualizarAsync(ct, p));
    }

    private async void VerPlantaciones(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ConsultaRelacionadaPage), new ShellNavigationQueryParameters { { "tipo", "plantaciones" } });

    private async void VerDiagnosticos(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(ConsultaRelacionadaPage), new ShellNavigationQueryParameters { { "tipo", "diagnosticos" } });
}
