using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class PlantacionesPage : ContentPage
{
    private readonly OperacionPagina operacion = new();
    private readonly PlantacionesViewModel modelo = new();
    private bool cargando;
    public PlantacionesPage()
    {
        InitializeComponent();
        BindingContext = modelo;
        FiltroProductor.ItemDisplayBinding = new Binding(nameof(ProductorMuestra.Nombre));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await operacion.EjecutarAsync(this, async (ct, p) => {
        int anterior = (FiltroProductor.SelectedItem as ProductorMuestra)?.IdProductor ?? 0;
        var opciones = await ProductoresViewModel.ConsultarProductoresAsync(ct);
        p.Report(0.5); await modelo.CargarAsync(ct); ct.ThrowIfCancellationRequested();
        cargando = true;
        opciones.Insert(0, new ProductorMuestra { Nombre = "Todos los productores" });
        FiltroProductor.ItemsSource = opciones;
        FiltroProductor.SelectedIndex = Math.Max(0, opciones.FindIndex(x => x.IdProductor == anterior));
        cargando = false;
        ActualizarLista();
        });
    }

    private void ActualizarLista()
    {
        if (cargando || Busqueda is null || FiltroProductor is null || Total is null || Coincidencias is null || TotalProductores is null) return;
        int id = (FiltroProductor.SelectedItem as ProductorMuestra)?.IdProductor ?? 0;
        modelo.Filtrar(Busqueda.Text ?? "", id);
        Total.Text = modelo.Total.ToString("00");
        TotalProductores.Text = $"{modelo.TotalProductores} productores asociados";
        Coincidencias.Text = $"{modelo.Plantaciones.Count} coincidencias · última consulta";
    }

    private void CambiarBusqueda(object sender, TextChangedEventArgs e) => ActualizarLista();
    private void CambiarProductor(object sender, EventArgs e) => ActualizarLista();
    private void Limpiar(object sender, EventArgs e)
    {
        Busqueda.Text = "";
        FiltroProductor.SelectedIndex = 0;
        ActualizarLista();
    }

    private async void Nuevo(object sender, EventArgs e) { if (!operacion.Ocupada) await Shell.Current.GoToAsync(nameof(FormularioPlantacionPage)); }

    private async void Detalle(object sender, EventArgs e)
    {
        if (operacion.Ocupada) return;
        if (sender is Button boton && boton.CommandParameter is PlantacionMuestra plantacion)
            await Shell.Current.GoToAsync(nameof(DetallePlantacionPage), new ShellNavigationQueryParameters { { "plantacion", plantacion } });
    }

    private async void Editar(object sender, EventArgs e)
    {
        if (operacion.Ocupada) return;
        if (sender is Button boton && boton.CommandParameter is PlantacionMuestra plantacion)
            await Shell.Current.GoToAsync(nameof(FormularioPlantacionPage), new ShellNavigationQueryParameters { { "plantacion", plantacion } });
    }

    private async void Eliminar(object sender, EventArgs e)
    {
        if (sender is not Button boton || boton.CommandParameter is not PlantacionMuestra plantacion) return;
        if (operacion.Ocupada) return;
        if (await DisplayAlertAsync("Eliminar plantación", $"¿Eliminar {plantacion.Ubicacion} de la base de datos?", "Eliminar", "Cancelar"))
        {
            await operacion.EjecutarAsync(this, async (ct, p) => { await modelo.EliminarAsync(plantacion.IdPlantacion, ct); p.Report(0.5); await modelo.CargarAsync(ct); ActualizarLista(); }, escritura: true);
        }
    }
}
