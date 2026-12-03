namespace AgroDiagnosticoPlatano.Models;

public class SigatokaAmarilla : AfeccionFoliar
{
    public SigatokaAmarilla()
        : base("Sigatoka amarilla",
            "Pseudocercospora musae",
            "sigatoka_amarilla.png",
            "Enfermedad fúngica que produce lesiones en las hojas.")
    {
    }

    public override string ObtenerSintomas() =>
        "Estrías amarillentas y lesiones marrones que pueden presentar halos amarillos.";

    public override string ObtenerPrevencion() =>
        "Vigilar la evolución de las manchas y solicitar confirmación técnica antes de aplicar tratamientos.";
}
