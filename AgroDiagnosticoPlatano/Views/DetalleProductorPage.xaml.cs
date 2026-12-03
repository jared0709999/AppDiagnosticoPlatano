using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class DetalleProductorPage : ContentPage, IQueryAttributable
{
    private readonly OperacionPagina operacion = new();
    private int idProductor;
    public DetalleProductorPage() => InitializeComponent();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("productor", out var valor) && valor is ProductorMuestra productor)
        {
            BindingContext = productor;
            idProductor = productor.IdProductor;
            ResumenPlantaciones.Text = "Consultando...";
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (idProductor <= 0) return;
        await operacion.EjecutarAsync(this, async (ct, p) => {
            var plantaciones = await PlantacionesViewModel.ConsultarAsync(ct, idProductor);
            ResumenPlantaciones.Text = plantaciones.Count == 0 ? "Sin plantaciones registradas." : string.Join("\n", plantaciones.Select(x => $"• {x.Ubicacion} · {x.SuperficieTexto}"));
        });
    }

    private async void Volver(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
