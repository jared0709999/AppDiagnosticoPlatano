using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class HistorialPage : ContentPage
{
    private readonly OperacionPagina operacion = new();
    private readonly HistorialViewModel modelo = new();

    public HistorialPage()
    {
        InitializeComponent();
        BindingContext = modelo;
        FiltroParte.SelectedIndex = 0;
        ActualizarLista();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await operacion.EjecutarAsync(this, async (ct, p) => { await modelo.CargarAsync(ct); ActualizarLista(); });
    }

    private void CambiarFiltro(object sender, EventArgs e) => ActualizarLista();

    private void ActualizarLista()
    {
        // Los eventos pueden dispararse mientras se construye el XAML.
        if (Busqueda is null || FiltroParte is null || Total is null) return;
        modelo.Filtrar(Busqueda.Text ?? "", FiltroParte.SelectedItem as string ?? "Todas");
        Total.Text = modelo.Registros.Count.ToString();
    }

    private void LimpiarFiltros(object sender, EventArgs e)
    {
        Busqueda.Text = "";
        FiltroParte.SelectedIndex = 0;
        ActualizarLista();
    }

    private async void VerDetalle(object sender, EventArgs e)
    {
        if (sender is Button boton && boton.CommandParameter is DiagnosticoMuestra registro)
        {
            var parametros = new ShellNavigationQueryParameters { { "registro", registro } };
            await Shell.Current.GoToAsync(nameof(DetalleDiagnosticoPage), parametros);
        }
    }

    private async void VerResultado(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ResultadoPage));
    }
}
