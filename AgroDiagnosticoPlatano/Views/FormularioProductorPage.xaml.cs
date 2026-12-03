using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.ViewModels;

namespace AgroDiagnosticoPlatano.Views;

public partial class FormularioProductorPage : ContentPage, IQueryAttributable
{
    private readonly OperacionPagina operacion = new();
    private readonly ProductoresViewModel modelo = new();
    private int id;
    private bool guardando;

    public FormularioProductorPage() => InitializeComponent();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("productor", out var valor) && valor is ProductorMuestra productor)
        {
            id = productor.IdProductor;
            Title = "Editar productor";
            Encabezado.Text = "Editar datos generales";
            Nombre.Text = productor.Nombre;
            Telefono.Text = productor.Telefono;
            Direccion.Text = productor.Direccion;
        }
    }

    private async void Guardar(object sender, EventArgs e)
    {
        if (guardando) return;
        string nombre = (Nombre.Text ?? "").Trim();
        string telefono = (Telefono.Text ?? "").Trim();
        string direccion = (Direccion.Text ?? "").Trim();
        ErrorNombre.IsVisible = nombre.Length == 0 || nombre.Length > 100;
        ErrorTelefono.IsVisible = telefono.Length > 0 && (telefono.Length != 10 || !telefono.All(c => c >= '0' && c <= '9'));
        if (ErrorNombre.IsVisible || ErrorTelefono.IsVisible) return;
        if (direccion.Length > 150) { await DisplayAlertAsync("Dirección inválida", "Máximo 150 caracteres.", "Aceptar"); return; }
        guardando = true;
        try
        {
            await operacion.EjecutarAsync(this, async (ct, p) => { await modelo.GuardarAsync(id, nombre, telefono, direccion, ct); await Shell.Current.GoToAsync(".."); }, escritura: true);
        }
        finally { guardando = false; }
    }

    private async void Cancelar(object sender, EventArgs e) { if (!guardando) await Shell.Current.GoToAsync(".."); }
}
