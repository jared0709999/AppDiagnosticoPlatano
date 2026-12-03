using System.Collections.ObjectModel;

namespace AgroDiagnosticoPlatano.Helpers;

public class FiltroColeccion<T> where T : class
{
    public void Actualizar(IEnumerable<T> origen, ObservableCollection<T> destino,
        Func<T, bool> cumple)
    {
        destino.Clear();
        foreach (T registro in origen)
        {
            if (cumple(registro))
                destino.Add(registro);
        }
    }
}
