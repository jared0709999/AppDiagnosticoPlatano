namespace AgroDiagnosticoPlatano.Models;

public abstract class AfeccionFoliar : AfeccionMuestra
{
    protected AfeccionFoliar(string nombre, string agente, string imagen, string descripcion)
        : base(nombre, "Enfermedades", "Hoja", agente, imagen, descripcion)
    {
    }
}
