
namespace AgroDiagnosticoPlatano;
using AgroDiagnosticoPlatano.ViewModels;
public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new InicioViewModel();
    }
}
