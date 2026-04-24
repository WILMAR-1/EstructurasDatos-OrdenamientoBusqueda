namespace AlgoritmosApp.Models;

/// <summary>
/// Modelo de ejemplo para demostrar ordenamiento de objetos complejos.
/// </summary>
public class Persona : IComparable<Persona>
{
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }

    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    /// <summary>
    /// Comparación por defecto (por Nombre).
    /// </summary>
    public int CompareTo(Persona? other)
    {
        if (other == null) return 1;
        return string.Compare(Nombre, other.Nombre, StringComparison.Ordinal);
    }

    public override string ToString()
    {
        return $"{Nombre} ({Edad} años)";
    }
}
