using AgroDiagnosticoPlatano.Models;

namespace AgroDiagnosticoPlatano.Views;

public partial class DetalleAfeccionPage : ContentPage, IQueryAttributable
{
    public DetalleAfeccionPage() => InitializeComponent();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("afeccion", out var valor) && valor is AfeccionMuestra afeccion)
            BindingContext = afeccion;
    }

    private async void Volver(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
