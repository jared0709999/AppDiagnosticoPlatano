namespace AgroDiagnosticoPlatano.Views;

public partial class ConfiguracionPage : ContentPage
{
    public ConfiguracionPage()
    {
        InitializeComponent();
    }

    private async void AcercaDe(object? sender, EventArgs e) =>
        await DisplayAlertAsync("Acerca de AgroDiagnóstico", "Aplicación para administrar cultivos de plátano y registrar evidencias de las hojas. El análisis automático de imágenes aún no está disponible.", "Aceptar");

    private async void Guia(object? sender, EventArgs e) =>
        await DisplayAlertAsync("Guía de uso", "Registra un productor y sus plantaciones. Puedes consultar los registros, revisar indicadores y guardar fotografías de las hojas.", "Aceptar");

    private async void Privacidad(object? sender, EventArgs e) =>
        await DisplayAlertAsync("Privacidad de la información", "Los datos y las fotografías se guardan en la computadora donde se ejecuta el servicio local. Utiliza datos de prueba.", "Aceptar");

    private async void Volver(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
