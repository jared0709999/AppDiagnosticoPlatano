using System.Collections.ObjectModel;
using AgroDiagnosticoPlatano.Helpers;
using AgroDiagnosticoPlatano.Models;

namespace AgroDiagnosticoPlatano.ViewModels;

public class EnfermedadesViewModel
{
    private readonly List<AfeccionMuestra> catalogo = new()
    {
        new SigatokaNegra(),
        new SigatokaAmarilla(),
        new HojaSana()
    };

    private readonly FiltroColeccion<AfeccionMuestra> filtro = new();
    public ObservableCollection<AfeccionMuestra> Afecciones { get; } = new();

    public EnfermedadesViewModel() => Filtrar("", "Todas");

    public void Filtrar(string texto, string tipo)
    {
        filtro.Actualizar(catalogo, Afecciones, afeccion =>
        {
            // Polimorfismo: se ejecuta el override de cada afección concreta.
            string sintomas = afeccion.ObtenerSintomas();
            bool coincideTexto = BuscadorTexto.Coincide<AfeccionMuestra>(afeccion, texto, sintomas);
            bool coincideTipo = tipo == "Todas" || afeccion.Tipo == tipo;
            return coincideTexto && coincideTipo;
        });
    }
}
