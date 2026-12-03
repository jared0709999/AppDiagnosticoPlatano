using AgroDiagnosticoPlatano.Services;
using System.Globalization;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class FormularioPlantacionPage : ContentPage, IQueryAttributable
{
    private readonly OperacionPagina operacion = new();
    private readonly PlantacionesViewModel modelo = new();
    private int id;
    private bool guardando;
    private List<ProductorMuestra> productores = new();
    private int idProductorInicial;

    public FormularioPlantacionPage()
    {
        InitializeComponent();
        Productor.ItemDisplayBinding = new Binding(nameof(ProductorMuestra.Nombre));
        BotonGuardar.IsEnabled = false;
        Fecha.Text = DateTime.Today.ToString("dd/MM/yyyy");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await operacion.EjecutarAsync(this, async (ct, p) => {
            productores = await ProductoresViewModel.ConsultarProductoresAsync(ct);
            Productor.ItemsSource = productores;
            Productor.SelectedIndex = productores.FindIndex(r => r.IdProductor == idProductorInicial);
            SinProductores.IsVisible = productores.Count == 0;
            BotonGuardar.IsEnabled = productores.Count > 0;
        });
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("plantacion", out var valor) && valor is PlantacionMuestra plantacion)
        {
            id = plantacion.IdPlantacion;
            Title = "Editar plantación";
            Encabezado.Text = "Editar datos del cultivo";
            idProductorInicial = plantacion.IdProductor;
            Ubicacion.Text = plantacion.Ubicacion;
            Superficie.Text = plantacion.Superficie.ToString(CultureInfo.InvariantCulture);
            Fecha.Text = plantacion.FechaTexto;
        }
    }

    private async void Guardar(object sender, EventArgs e)
    {
        if (guardando) return;
        var productor = Productor.SelectedItem as ProductorMuestra;
        string ubicacion = (Ubicacion.Text ?? "").Trim();
        // Acepta punto o coma decimal, pero no separadores de miles.
        string texto = (Superficie.Text ?? "").Trim().Replace(',', '.');
        bool superficieValida = decimal.TryParse(texto, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal superficie) && superficie > 0 && superficie <= 99999999.99m && decimal.Round(superficie, 2) == superficie;
        ErrorProductor.IsVisible = productor is null;
        ErrorUbicacion.IsVisible = ubicacion.Length == 0 || ubicacion.Length > 150;
        ErrorSuperficie.IsVisible = !superficieValida;
        if (productor is null || ErrorUbicacion.IsVisible || ErrorSuperficie.IsVisible) return;
        guardando = true;
        try
        {
            await operacion.EjecutarAsync(this, async (ct, p) => { await modelo.GuardarAsync(id, productor.IdProductor, ubicacion, superficie, ct); await Shell.Current.GoToAsync(".."); }, escritura: true);
        }
        finally { guardando = false; }
    }
    private async void Cancelar(object sender, EventArgs e) { if (!guardando) await Shell.Current.GoToAsync(".."); }
}
