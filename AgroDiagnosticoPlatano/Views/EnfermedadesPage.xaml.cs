using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class EnfermedadesPage : ContentPage
{
    private readonly EnfermedadesViewModel modelo = new();

    public EnfermedadesPage()
    {
        InitializeComponent();
        BindingContext = modelo;
        FiltroTipo.SelectedIndex = 0;
        ActualizarLista();
    }

    private void CambiarFiltro(object sender, EventArgs e) => ActualizarLista();

    private void ActualizarLista()
    {
        if (Busqueda is null || FiltroTipo is null || Total is null) return;
        modelo.Filtrar(Busqueda.Text ?? "", FiltroTipo.SelectedItem as string ?? "Todas");
        Total.Text = $"{modelo.Afecciones.Count} fichas · catálogo educativo local";
    }

    private void LimpiarFiltros(object sender, EventArgs e)
    {
        Busqueda.Text = "";
        FiltroTipo.SelectedIndex = 0;
        ActualizarLista();
    }

    private async void VerDetalle(object sender, EventArgs e)
    {
        if (sender is Button boton && boton.CommandParameter is AfeccionMuestra afeccion)
        {
            var parametros = new ShellNavigationQueryParameters { { "afeccion", afeccion } };
            await Shell.Current.GoToAsync(nameof(DetalleAfeccionPage), parametros);
        }
    }
}
