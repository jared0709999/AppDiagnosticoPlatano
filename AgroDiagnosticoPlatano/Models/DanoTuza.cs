namespace AgroDiagnosticoPlatano.Models;

public class DanoTuza : AfeccionMuestra
{
    public DanoTuza()
        : base("Daño por tuza",
            "Plagas",
            "Base de la planta",
            "Roedor excavador",
            "dano_tuza.png",
            "Daño físico causado por roeduras en la base o raíces del cultivo.")
    {
    }

    public override string ObtenerSintomas() =>
        "Pérdida de tejido, marcas de roedura y posibles túneles o montículos cercanos.";

    public override string ObtenerPrevencion() =>
        "Inspeccionar la base y el terreno; consultar a un especialista sobre manejo integrado de roedores.";
}
