using AgroDiagnosticoPlatano.Interfaces;

namespace AgroDiagnosticoPlatano.Models;

public abstract class AfeccionMuestra : IBuscable, IGuiaCampo
{
    private string nombre = "";
    private string descripcion = "";

    public string Nombre
    {
        get => nombre;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre de la afección es obligatorio.", nameof(value));
            nombre = value.Trim();
        }
    }

    public string Descripcion
    {
        get => descripcion;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La descripción es obligatoria.", nameof(value));
            descripcion = value.Trim();
        }
    }

    public string Tipo { get; }
    public string Parte { get; }
    public string Agente { get; }
    public string Imagen { get; }

    public string Sintomas => ObtenerSintomas();
    public string Prevencion => ObtenerPrevencion();

    protected AfeccionMuestra(string nombre, string tipo, string parte,
        string agente, string imagen, string descripcion)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        Tipo = tipo;
        Parte = parte;
        Agente = agente;
        Imagen = imagen;
    }

    public abstract string ObtenerSintomas();
    public abstract string ObtenerPrevencion();

    public string ObtenerTextoBusqueda() => Nombre + " " + Parte + " " + Agente;
}
