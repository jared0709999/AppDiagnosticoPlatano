namespace AgroDiagnosticoPlatano.Models;

public class Nematodos : AfeccionMuestra
{
    public Nematodos()
        : base("Nemátodos",
            "Plagas",
            "Raíz",
            "Nemátodos fitoparásitos",
            "nematodos.png",
            "Organismos que pueden dañar el sistema radicular y reducir el anclaje de la planta.")
    {
    }

    public override string ObtenerSintomas() =>
        "Lesiones marrones o rojizas en raíces, debilitamiento y pérdida de anclaje.";

    public override string ObtenerPrevencion() =>
        "Utilizar material de siembra sano y solicitar un análisis de raíces y suelo cuando exista sospecha.";
}
