namespace AgroDiagnosticoPlatano.Models;

public class SigatokaNegra : AfeccionFoliar
{
    public SigatokaNegra()
        : base("Sigatoka negra",
            "Pseudocercospora fijiensis",
            "sigatoka_negra.png",
            "Enfermedad fúngica que afecta el tejido foliar.")
    {
    }

    public override string ObtenerSintomas() =>
        "Estrías oscuras, manchas necróticas y pérdida de tejido verde.";

    public override string ObtenerPrevencion() =>
        "Inspeccionar las hojas regularmente y consultar al técnico agrícola sobre el manejo sanitario.";
}
