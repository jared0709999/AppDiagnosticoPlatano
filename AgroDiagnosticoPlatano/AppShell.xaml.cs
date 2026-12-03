
using AgroDiagnosticoPlatano.Views;

namespace AgroDiagnosticoPlatano;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(DiagnosticoPage),
            typeof(DiagnosticoPage));

        Routing.RegisterRoute(
            nameof(HistorialPage),
            typeof(HistorialPage));

        Routing.RegisterRoute(
            nameof(EnfermedadesPage),
            typeof(EnfermedadesPage));

        Routing.RegisterRoute(
            nameof(ProductoresPage),
            typeof(ProductoresPage));

        Routing.RegisterRoute(
            nameof(PlantacionesPage),
            typeof(PlantacionesPage));

        Routing.RegisterRoute(nameof(DetalleDiagnosticoPage), typeof(DetalleDiagnosticoPage));
        Routing.RegisterRoute(nameof(ResultadoPage), typeof(ResultadoPage));
        Routing.RegisterRoute(nameof(DetalleAfeccionPage), typeof(DetalleAfeccionPage));
        Routing.RegisterRoute(nameof(FormularioProductorPage), typeof(FormularioProductorPage));
        Routing.RegisterRoute(nameof(DetalleProductorPage), typeof(DetalleProductorPage));
        Routing.RegisterRoute(nameof(FormularioPlantacionPage), typeof(FormularioPlantacionPage));
        Routing.RegisterRoute(nameof(DetallePlantacionPage), typeof(DetallePlantacionPage));
        Routing.RegisterRoute(nameof(ConsultaRelacionadaPage), typeof(ConsultaRelacionadaPage));
        Routing.RegisterRoute(nameof(ConfiguracionPage), typeof(ConfiguracionPage));

        Routing.RegisterRoute(
            nameof(ConsultasPage),
            typeof(ConsultasPage));
    }
}
