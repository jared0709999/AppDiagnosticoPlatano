using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class ProductoresPage : ContentPage
{
    private readonly OperacionPagina operacion = new();
    private readonly ProductoresViewModel modelo = new();

    public ProductoresPage()
    {
        InitializeComponent();
        BindingContext = modelo;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await operacion.EjecutarAsync(this, async (ct, p) => { await modelo.CargarAsync(ct); ct.ThrowIfCancellationRequested(); ActualizarLista(); });
    }

    private void ActualizarLista()
    {
        if (Busqueda is null || Total is null || Coincidencias is null) return;
        modelo.Filtrar(Busqueda.Text ?? "");
        Total.Text = modelo.Total.ToString("00");
        Coincidencias.Text = $"{modelo.Productores.Count} coincidencias · última consulta";
    }

    private void CambiarBusqueda(object sender, TextChangedEventArgs e) => ActualizarLista();
    private void Limpiar(object sender, EventArgs e) { Busqueda.Text = ""; ActualizarLista(); }
    private async void Nuevo(object sender, EventArgs e) { if (!operacion.Ocupada) await Shell.Current.GoToAsync(nameof(FormularioProductorPage)); }

    private async void Detalle(object sender, EventArgs e)
    {
        if (operacion.Ocupada) return;
        if (sender is Button boton && boton.CommandParameter is ProductorMuestra productor)
            await Shell.Current.GoToAsync(nameof(DetalleProductorPage), new ShellNavigationQueryParameters { { "productor", productor } });
    }

    private async void Editar(object sender, EventArgs e)
    {
        if (operacion.Ocupada) return;
        if (sender is Button boton && boton.CommandParameter is ProductorMuestra productor)
            await Shell.Current.GoToAsync(nameof(FormularioProductorPage), new ShellNavigationQueryParameters { { "productor", productor } });
    }

    private async void Eliminar(object sender, EventArgs e)
    {
        if (sender is not Button boton || boton.CommandParameter is not ProductorMuestra productor) return;
        if (operacion.Ocupada) return;
        if (await DisplayAlertAsync("Eliminar productor", $"¿Eliminar a {productor.Nombre} de la base de datos?", "Eliminar", "Cancelar"))
            await operacion.EjecutarAsync(this, async (ct, p) => {
                await modelo.EliminarAsync(productor.IdProductor, ct); p.Report(0.5);
                await modelo.CargarAsync(ct); ActualizarLista();
            }, escritura: true);
    }
}
