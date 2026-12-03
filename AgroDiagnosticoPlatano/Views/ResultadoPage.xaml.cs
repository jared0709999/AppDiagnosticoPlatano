using AgroDiagnosticoPlatano.Models;
using Microsoft.Maui.Graphics;

namespace AgroDiagnosticoPlatano.Views;

public partial class ResultadoPage : ContentPage, IQueryAttributable
{
    public ResultadoPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("resultado", out var valor) || valor is not ResultadoFoliarApi resultado)
            return;

        CategoriaTexto.Text = resultado.Aceptado ? NombreCategoria(resultado.Categoria) : "No concluyente";
        EstadoTexto.Text = resultado.Aceptado
            ? "Predicción aceptada por los umbrales del modelo. Requiere confirmación en campo."
            : "No se alcanzaron los criterios de aceptación. No se asigna una enfermedad.";
        ModeloTexto.Text = $"MobileNetV2 · versión {resultado.VersionModelo}";
        CriteriosTexto.Text = $"Puntuación mayor: {resultado.PuntajeMaximo:P2} · margen: {resultado.Margen * 100:F2} puntos.\nUmbral: {resultado.Umbral:P0} · margen mínimo: {resultado.MargenMinimo * 100:F0} puntos.\nLas puntuaciones no son certeza diagnóstica.";
        PanelPuntajes.Children.Clear();
        foreach (var puntaje in resultado.Puntajes)
        {
            PanelPuntajes.Children.Add(new Label
            {
                Text = $"{NombreCategoria(puntaje.Categoria)}: {puntaje.Puntaje:P2}",
                TextColor = Color.FromArgb("#192E26")
            });
            PanelPuntajes.Children.Add(new ProgressBar
            {
                Progress = Math.Clamp(puntaje.Puntaje, 0, 1),
                ProgressColor = Color.FromArgb("#287553")
            });
        }
        if (query.TryGetValue("foto", out var archivo) && archivo is byte[] imagen)
        {
            ImagenAnalizada.Source = ImageSource.FromStream(() => new MemoryStream(imagen, writable: false));
            ImagenAnalizada.IsVisible = true;
            SinFoto.IsVisible = false;
        }
        if (query.TryGetValue("notas", out var notas) && notas is string texto && !string.IsNullOrWhiteSpace(texto))
            NotasTexto.Text = texto;
        RecomendacionTexto.Text = resultado.Aceptado
            ? "Verifica el resultado con un especialista agrícola antes de tomar decisiones de manejo."
            : "Toma otra fotografía enfocada, con buena luz, y consulta a un especialista si persisten dudas.";
    }

    private static string NombreCategoria(string categoria) => categoria switch
    {
        "sana" => "Hoja visualmente sana",
        "sigatoka_negra" => "Sigatoka negra",
        "sigatoka_amarilla" => "Sigatoka amarilla",
        _ => "No concluyente"
    };

    private async void Volver(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
