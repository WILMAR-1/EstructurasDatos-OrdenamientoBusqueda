namespace AlgoritmosApp.Services;

/// <summary>
/// Servicio con implementaciones de algoritmos de búsqueda.
/// </summary>
public class BusquedaService
{
    /// <summary>
    /// Busca un valor usando búsqueda lineal y retorna los pasos realizados.
    /// </summary>
    public (int indice, List<string> pasos) BusquedaLineal(int[] arreglo, int objetivo)
    {
        var pasos = new List<string>();
        pasos.Add($"Arreglo: [{string.Join(", ", arreglo)}]");
        pasos.Add($"Buscando: {objetivo}\n");

        for (int i = 0; i < arreglo.Length; i++)
        {
            pasos.Add($"Comparar arreglo[{i}] = {arreglo[i]} con {objetivo} → {(arreglo[i] == objetivo ? "¡ENCONTRADO!" : "No coincide")}");

            if (arreglo[i] == objetivo)
            {
                pasos.Add($"\nResultado: Encontrado en el índice {i} después de {i + 1} comparación(es).");
                return (i, pasos);
            }
        }

        pasos.Add($"\nResultado: No encontrado después de {arreglo.Length} comparación(es).");
        return (-1, pasos);
    }

    /// <summary>
    /// Busca un valor usando búsqueda binaria y retorna los pasos realizados.
    /// El arreglo debe estar ordenado.
    /// </summary>
    public (int indice, List<string> pasos) BusquedaBinaria(int[] arreglo, int objetivo)
    {
        var pasos = new List<string>();
        pasos.Add($"Arreglo ordenado: [{string.Join(", ", arreglo)}]");
        pasos.Add($"Buscando: {objetivo}\n");

        int inicio = 0;
        int fin = arreglo.Length - 1;
        int iteracion = 1;

        while (inicio <= fin)
        {
            int medio = (inicio + fin) / 2;
            pasos.Add($"Iteración {iteracion}: inicio={inicio}, fin={fin}, medio={medio}, arreglo[{medio}]={arreglo[medio]}");

            if (arreglo[medio] == objetivo)
            {
                pasos.Add($"  → arreglo[{medio}] == {objetivo} → ¡ENCONTRADO!");
                pasos.Add($"\nResultado: Encontrado en el índice {medio} después de {iteracion} iteración(es).");
                return (medio, pasos);
            }
            else if (arreglo[medio] < objetivo)
            {
                pasos.Add($"  → {arreglo[medio]} < {objetivo} → Buscar en mitad derecha");
                inicio = medio + 1;
            }
            else
            {
                pasos.Add($"  → {arreglo[medio]} > {objetivo} → Buscar en mitad izquierda");
                fin = medio - 1;
            }

            iteracion++;
        }

        pasos.Add($"\nResultado: No encontrado después de {iteracion - 1} iteración(es).");
        return (-1, pasos);
    }

    /// <summary>
    /// Busca un valor usando búsqueda por interpolación y retorna los pasos.
    /// El arreglo debe estar ordenado y con distribución uniforme.
    /// </summary>
    public (int indice, List<string> pasos) BusquedaInterpolacion(int[] arreglo, int objetivo)
    {
        var pasos = new List<string>();
        pasos.Add($"Arreglo ordenado: [{string.Join(", ", arreglo)}]");
        pasos.Add($"Buscando: {objetivo}\n");

        int inicio = 0;
        int fin = arreglo.Length - 1;
        int iteracion = 1;

        while (inicio <= fin && objetivo >= arreglo[inicio] && objetivo <= arreglo[fin])
        {
            if (inicio == fin)
            {
                if (arreglo[inicio] == objetivo)
                {
                    pasos.Add($"Iteración {iteracion}: único elemento arreglo[{inicio}]={arreglo[inicio]} → ¡ENCONTRADO!");
                    pasos.Add($"\nResultado: Encontrado en el índice {inicio} después de {iteracion} iteración(es).");
                    return (inicio, pasos);
                }
                break;
            }

            int pos = inicio + ((objetivo - arreglo[inicio]) * (fin - inicio)) / (arreglo[fin] - arreglo[inicio]);

            pasos.Add($"Iteración {iteracion}: inicio={inicio}, fin={fin}, pos estimada={pos}, arreglo[{pos}]={arreglo[pos]}");

            if (arreglo[pos] == objetivo)
            {
                pasos.Add($"  → arreglo[{pos}] == {objetivo} → ¡ENCONTRADO!");
                pasos.Add($"\nResultado: Encontrado en el índice {pos} después de {iteracion} iteración(es).");
                return (pos, pasos);
            }
            else if (arreglo[pos] < objetivo)
            {
                pasos.Add($"  → {arreglo[pos]} < {objetivo} → Buscar después de posición {pos}");
                inicio = pos + 1;
            }
            else
            {
                pasos.Add($"  → {arreglo[pos]} > {objetivo} → Buscar antes de posición {pos}");
                fin = pos - 1;
            }

            iteracion++;
        }

        pasos.Add($"\nResultado: No encontrado después de {iteracion - 1} iteración(es).");
        return (-1, pasos);
    }

    /// <summary>
    /// Genera un arreglo ordenado para pruebas de búsqueda.
    /// </summary>
    public int[] GenerarArregloOrdenado(int cantidad, int paso = 3)
    {
        return Enumerable.Range(0, cantidad).Select(i => i * paso + 1).ToArray();
    }
}
