using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class ConsultaRelacionadaPage : ContentPage, IQueryAttributable
{
    private readonly OperacionPagina operacion = new();
    private readonly ConsultasViewModel modelo = new();
    public ConsultaRelacionadaPage()
    {
        InitializeComponent();
        BindingContext = modelo;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        bool diagnosticos = query.TryGetValue("tipo", out var tipo) && tipo is string valor && valor == "diagnosticos";
        Encabezado.Text = diagnosticos ? "Diagnósticos por plantación" : "Productores y plantaciones";
        Descripcion.Text = diagnosticos
            ? "Diagnósticos registrados en SQL Server, con su plantación y predicción cuando existe."
            : "Plantaciones y productores relacionados mediante JOIN de SQL Server.";
        ListaPlantaciones.IsVisible = !diagnosticos;
        ListaDiagnosticos.IsVisible = diagnosticos;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await operacion.EjecutarAsync(this, (ct, p) => modelo.ActualizarAsync(ct, p));
    }

    private async void Volver(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
