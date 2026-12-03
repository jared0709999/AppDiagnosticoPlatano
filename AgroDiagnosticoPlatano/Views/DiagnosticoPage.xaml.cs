using AgroDiagnosticoPlatano.Models;
using AgroDiagnosticoPlatano.Services;
using AgroDiagnosticoPlatano.ViewModels;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace AgroDiagnosticoPlatano.Views;

public partial class DiagnosticoPage : ContentPage
{
    private readonly List<CheckBox> casillas = new();
    private byte[]? foto;
    private readonly OperacionPagina operacion = new();
    private bool guardada;

    public DiagnosticoPage()
    {
        InitializeComponent();
        Plantacion.ItemDisplayBinding = new Binding(nameof(PlantacionMuestra.Ubicacion));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Plantacion.ItemsSource is not null) return;
        await operacion.EjecutarAsync(this, async (ct, p) => Plantacion.ItemsSource = await PlantacionesViewModel.ConsultarAsync(ct));
    }

    private async void ContinuarDatos(object sender, EventArgs e)
    {
        if (operacion.Ocupada || guardada) return;
        if (Plantacion.SelectedIndex < 0 || Parte.SelectedIndex < 0)
        {
            await DisplayAlertAsync("Datos pendientes", "Selecciona la plantación y la parte afectada.", "Aceptar");
            return;
        }
        PanelFoto.IsVisible = true;
        PanelSintomas.IsVisible = Modalidad.SelectedIndex != 0;
        CargarSintomas();
        MostrarPaso(2);
    }

    private void CargarSintomas()
    {
        ListaSintomas.Children.Clear();
        casillas.Clear();
        string[] sintomas = { "Estrías oscuras", "Manchas amarillas", "Lesiones marrones", "Tejido seco" };
        foreach (string sintoma in sintomas)
        {
            var casilla = new CheckBox { Color = Color.FromArgb("#287553"), ClassId = sintoma };
            var fila = new HorizontalStackLayout { Spacing = 8 };
            fila.Children.Add(casilla);
            fila.Children.Add(new Label { Text = sintoma, TextColor = Color.FromArgb("#192E26"), VerticalOptions = LayoutOptions.Center });
            ListaSintomas.Children.Add(fila);
            casillas.Add(casilla);
        }
    }

    private async void CamaraDemo(object sender, EventArgs e) => await ElegirFoto(true);
    private async void GaleriaDemo(object sender, EventArgs e) => await ElegirFoto(false);
    private async Task ElegirFoto(bool camara)
    {
        if (operacion.Ocupada || guardada) return;
        await operacion.EjecutarAsync(this, async (ct, p) => {
            // MAUI 10+ permite reducir y orientar la imagen en el selector.
            var opciones = new MediaPickerOptions
            {
                SelectionLimit = 1,
                MaximumWidth = 1024,
                MaximumHeight = 1024,
                CompressionQuality = 80,
                RotateImage = true,
                PreserveMetaData = false
            };
            FileResult? archivo = camara ? await MediaPicker.Default.CapturePhotoAsync(opciones) :
                (await MediaPicker.Default.PickPhotosAsync(opciones)).FirstOrDefault();
            ct.ThrowIfCancellationRequested();
            if (archivo is null) return;
            foto = null; FotoTexto.Text = "Sin fotografía";
            FotoPrevia.Source = null; FotoPrevia.IsVisible = false; IconoFoto.IsVisible = true;
            p.Report(0.25);
            await using var entrada = await archivo.OpenReadAsync();
            using var memoria = new MemoryStream();
            var buffer = new byte[81920];
            int leidos;
            while ((leidos = await entrada.ReadAsync(buffer.AsMemory(), ct)) > 0) {
                if (memoria.Length + leidos > 2 * 1024 * 1024) throw new InvalidOperationException("La foto sigue superando 2 MiB después del procesamiento. Selecciona otra imagen JPEG/PNG.");
                await memoria.WriteAsync(buffer.AsMemory(0, leidos), ct);
            }
            var bytes = memoria.ToArray();
            if (bytes.Length < 8 || !(bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255 || bytes.Take(8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10})))
                throw new InvalidOperationException("Selecciona una imagen JPEG o PNG.");
            ct.ThrowIfCancellationRequested();
            foto = bytes;
            FotoPrevia.Source = ImageSource.FromStream(() => new MemoryStream(bytes, writable: false));
            FotoPrevia.IsVisible = true; IconoFoto.IsVisible = false;
            p.Report(0.9);
            FotoTexto.Text = $"Fotografía seleccionada · {bytes.Length / 1024} KiB";
        });
    }

    private string DescripcionEvidencia() => PanelSintomas.IsVisible ? string.Join("; ", casillas.Where(c => c.IsChecked).Select(c => c.ClassId).Append((Observaciones.Text ?? "").Trim()).Where(x => !string.IsNullOrWhiteSpace(x))) : "";

    private async void GuardarEvidencia(object sender, EventArgs e)
    {
        if (guardada || operacion.Ocupada) return;
        if (Plantacion.SelectedItem is not PlantacionMuestra planta || foto is null || !PanelFoto.IsVisible) {
            await DisplayAlertAsync("Evidencia pendiente", "El esquema exige fotografía. Los diagnósticos solo por síntomas requieren una decisión de base de datos.", "Aceptar"); return;
        }
        var descripcion = DescripcionEvidencia();
        if (descripcion.Length > 255) { await DisplayAlertAsync("Observaciones extensas", "Reduce síntomas y observaciones a 255 caracteres en total.", "Aceptar"); return; }
        await operacion.EjecutarAsync(this, async (ct, p) => {
            p.Report(0.25);
            var resultado = await AgroApi.EvidenciaAsync(planta.IdPlantacion, Parte.SelectedItem?.ToString() ?? "", descripcion, foto!, ct);
            guardada = true; foto = null; BotonEvidencia.IsEnabled = false; BotonAnalizar.IsEnabled = false;
            FotoPrevia.Source = null;
            EstadoEvidencia.Text = $"Evidencia #{resultado.IdImagen} guardada. Análisis no ejecutado.";
            await DisplayAlertAsync("Evidencia guardada", EstadoEvidencia.Text, "Aceptar");
        }, escritura: true);
    }

    private async void RevisarDatos(object sender, EventArgs e)
    {
        if (operacion.Ocupada || guardada) return;
        if (PanelFoto.IsVisible && foto is null)
        {
            await DisplayAlertAsync("Evidencia pendiente", "Selecciona una fotografía.", "Aceptar");
            return;
        }
        var seleccionados = casillas.Where(c => c.IsChecked).Select(c => c.ClassId).ToList();
        Resumen.Text = $"Plantación: {(Plantacion.SelectedItem as PlantacionMuestra)?.Ubicacion}\nParte: {Parte.SelectedItem}\nModalidad: {Modalidad.SelectedItem}\nFotografía: {(PanelFoto.IsVisible ? "Archivo seleccionado" : "No aplica")}\nSíntomas: {(PanelSintomas.IsVisible ? string.Join(", ", seleccionados) : "No aplica")}\nObservaciones: {(PanelSintomas.IsVisible ? Observaciones.Text : "No aplica")}";
        BotonEvidencia.IsEnabled = PanelFoto.IsVisible && foto is not null;
        BotonAnalizar.IsEnabled = foto is not null;
        EstadoEvidencia.Text = "Evidencia lista para analizar.";
        MostrarPaso(3);
    }

    private async void AnalizarFoto(object sender, EventArgs e)
    {
        if (operacion.Ocupada || guardada || foto is null) return;
        byte[] imagen = foto;
        string notas = DescripcionEvidencia();
        BotonAnalizar.IsEnabled = false;
        BotonEvidencia.IsEnabled = false;
        IndicadorAnalisis.IsVisible = true;
        IndicadorAnalisis.IsRunning = true;
        EstadoEvidencia.Text = "Analizando fotografía…";
        try
        {
            await operacion.EjecutarAsync(this, async (ct, p) =>
            {
                p.Report(0.25);
                var resultado = await AgroApi.ClasificarAsync(imagen, ct);
                ct.ThrowIfCancellationRequested();
                p.Report(0.85);
                var parametros = new ShellNavigationQueryParameters
                {
                    { "resultado", resultado },
                    { "foto", imagen },
                    { "notas", notas }
                };
                await Shell.Current.GoToAsync(nameof(ResultadoPage), parametros);
                EstadoEvidencia.Text = "Análisis recibido. No se ha guardado un diagnóstico.";
            });
        }
        finally
        {
            IndicadorAnalisis.IsRunning = false;
            IndicadorAnalisis.IsVisible = false;
            if (EstadoEvidencia.Text == "Analizando fotografía…")
                EstadoEvidencia.Text = "Análisis no confirmado. Puedes volver a intentarlo.";
            BotonAnalizar.IsEnabled = !guardada && foto is not null;
            BotonEvidencia.IsEnabled = !guardada && foto is not null;
        }
    }

    private void RegresarDatos(object sender, EventArgs e) { if (!operacion.Ocupada && !guardada) MostrarPaso(1); }
    private void RegresarEvidencia(object sender, EventArgs e) { if (!operacion.Ocupada && !guardada) MostrarPaso(2); }

    // Solo controla la navegación visual, no ejecuta diagnósticos.
    private void MostrarPaso(int paso)
    {
        PasoDatos.IsVisible = paso == 1;
        PasoEvidencia.IsVisible = paso == 2;
        PasoRevision.IsVisible = paso == 3;
        PasoBarra.Progress = paso / 3.0;
        PasoTexto.Text = paso switch
        {
            1 => "01 / 03  ·  Datos del cultivo",
            2 => "02 / 03  ·  Evidencia",
            _ => "03 / 03  ·  Revisión"
        };
    }
}
