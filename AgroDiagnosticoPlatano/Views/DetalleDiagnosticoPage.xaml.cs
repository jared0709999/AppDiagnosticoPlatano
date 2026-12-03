using AgroDiagnosticoPlatano.Models;

namespace AgroDiagnosticoPlatano.Views;

public partial class DetalleDiagnosticoPage : ContentPage, IQueryAttributable
{
    public DetalleDiagnosticoPage()
    {
        InitializeComponent();
    }

    // Shell entrega el registro seleccionado desde el historial.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("registro", out var valor) && valor is DiagnosticoMuestra registro)
        {
            Nombre.Text = registro.Afeccion;
            Referencia.Text = $"Diagnóstico registrado #{registro.Id:000}";
            Plantacion.Text = registro.Plantacion;
            Parte.Text = registro.Parte;
            Fecha.Text = registro.Fecha;
            Sintomas.Text = registro.Sintomas;
        }
    }

    private async void Volver(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
