using AgroDiagnosticoPlatano.Models;

namespace AgroDiagnosticoPlatano.Views;

public partial class DetallePlantacionPage : ContentPage, IQueryAttributable
{
    public DetallePlantacionPage() => InitializeComponent();
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("plantacion", out var valor) && valor is PlantacionMuestra plantacion)
            BindingContext = plantacion;
    }
    private async void Volver(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
