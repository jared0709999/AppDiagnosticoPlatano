namespace AgroDiagnosticoPlatano.Models;

public class HojaSana : AfeccionMuestra
{
    public HojaSana() : base("Hoja visualmente sana", "Estado sano", "Hoja",
        "Sin agente identificado", "agro_identidad.png",
        "Referencia de una hoja sin lesiones visibles de las sigatokas estudiadas.") { }

    public override string ObtenerSintomas() => "Sin estrías ni lesiones foliares visibles.";
    public override string ObtenerPrevencion() => "Continuar la inspección periódica. Una hoja visualmente sana no certifica la salud de toda la planta.";
}
