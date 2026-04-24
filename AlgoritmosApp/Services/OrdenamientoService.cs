namespace AlgoritmosApp.Services;

/// <summary>
/// Servicio con implementaciones de algoritmos de ordenamiento.
/// </summary>
public class OrdenamientoService
{
    /// <summary>
    /// Ordena un arreglo usando Bubble Sort y retorna los pasos realizados.
    /// </summary>
    public List<string> BubbleSort(int[] arreglo)
    {
        var pasos = new List<string>();
        int n = arreglo.Length;
        pasos.Add($"Arreglo inicial: [{string.Join(", ", arreglo)}]");

        for (int i = 0; i < n - 1; i++)
        {
            bool huboIntercambio = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arreglo[j] > arreglo[j + 1])
                {
                    (arreglo[j], arreglo[j + 1]) = (arreglo[j + 1], arreglo[j]);
                    huboIntercambio = true;
                    pasos.Add($"Paso: intercambiar [{arreglo[j]}] ↔ [{arreglo[j + 1]}] → [{string.Join(", ", arreglo)}]");
                }
            }
            if (!huboIntercambio) break;
        }

        pasos.Add($"Arreglo ordenado:  [{string.Join(", ", arreglo)}]");
        return pasos;
    }

    /// <summary>
    /// Ordena un arreglo usando QuickSort y retorna los pasos realizados.
    /// </summary>
    public List<string> QuickSort(int[] arreglo)
    {
        var pasos = new List<string>();
        pasos.Add($"Arreglo inicial: [{string.Join(", ", arreglo)}]");
        QuickSortRecursivo(arreglo, 0, arreglo.Length - 1, pasos, 0);
        pasos.Add($"Arreglo ordenado:  [{string.Join(", ", arreglo)}]");
        return pasos;
    }

    private void QuickSortRecursivo(int[] arreglo, int inicio, int fin, List<string> pasos, int nivel)
    {
        if (inicio >= fin) return;

        string indent = new string(' ', nivel * 2);
        int pivote = arreglo[fin];
        pasos.Add($"{indent}Pivote: {pivote} | Subarreglo: [{string.Join(", ", arreglo.Skip(inicio).Take(fin - inicio + 1))}]");

        int i = inicio - 1;
        for (int j = inicio; j < fin; j++)
        {
            if (arreglo[j] <= pivote)
            {
                i++;
                (arreglo[i], arreglo[j]) = (arreglo[j], arreglo[i]);
            }
        }

        (arreglo[i + 1], arreglo[fin]) = (arreglo[fin], arreglo[i + 1]);
        int posicionPivote = i + 1;
        pasos.Add($"{indent}Después de partición: [{string.Join(", ", arreglo.Skip(inicio).Take(fin - inicio + 1))}]");

        QuickSortRecursivo(arreglo, inicio, posicionPivote - 1, pasos, nivel + 1);
        QuickSortRecursivo(arreglo, posicionPivote + 1, fin, pasos, nivel + 1);
    }

    /// <summary>
    /// Ordena un arreglo usando Merge Sort y retorna los pasos realizados.
    /// </summary>
    public List<string> MergeSort(int[] arreglo)
    {
        var pasos = new List<string>();
        pasos.Add($"Arreglo inicial: [{string.Join(", ", arreglo)}]");
        MergeSortRecursivo(arreglo, 0, arreglo.Length - 1, pasos, 0);
        pasos.Add($"Arreglo ordenado:  [{string.Join(", ", arreglo)}]");
        return pasos;
    }

    private void MergeSortRecursivo(int[] arreglo, int inicio, int fin, List<string> pasos, int nivel)
    {
        if (inicio >= fin) return;

        string indent = new string(' ', nivel * 2);
        int medio = (inicio + fin) / 2;

        pasos.Add($"{indent}Dividir: [{string.Join(", ", arreglo.Skip(inicio).Take(fin - inicio + 1))}] → izq:[{string.Join(", ", arreglo.Skip(inicio).Take(medio - inicio + 1))}] der:[{string.Join(", ", arreglo.Skip(medio + 1).Take(fin - medio))}]");

        MergeSortRecursivo(arreglo, inicio, medio, pasos, nivel + 1);
        MergeSortRecursivo(arreglo, medio + 1, fin, pasos, nivel + 1);
        Merge(arreglo, inicio, medio, fin, pasos, indent);
    }

    private void Merge(int[] arreglo, int inicio, int medio, int fin, List<string> pasos, string indent)
    {
        int n1 = medio - inicio + 1;
        int n2 = fin - medio;

        int[] izq = new int[n1];
        int[] der = new int[n2];

        Array.Copy(arreglo, inicio, izq, 0, n1);
        Array.Copy(arreglo, medio + 1, der, 0, n2);

        int i = 0, j = 0, k = inicio;

        while (i < n1 && j < n2)
        {
            if (izq[i] <= der[j])
                arreglo[k++] = izq[i++];
            else
                arreglo[k++] = der[j++];
        }

        while (i < n1) arreglo[k++] = izq[i++];
        while (j < n2) arreglo[k++] = der[j++];

        pasos.Add($"{indent}Mezclar: [{string.Join(", ", arreglo.Skip(inicio).Take(fin - inicio + 1))}]");
    }

    /// <summary>
    /// Ordena un arreglo usando Insertion Sort y retorna los pasos realizados.
    /// </summary>
    public List<string> InsertionSort(int[] arreglo)
    {
        var pasos = new List<string>();
        int n = arreglo.Length;
        pasos.Add($"Arreglo inicial: [{string.Join(", ", arreglo)}]");

        for (int i = 1; i < n; i++)
        {
            int clave = arreglo[i];
            int j = i - 1;

            while (j >= 0 && arreglo[j] > clave)
            {
                arreglo[j + 1] = arreglo[j];
                j--;
            }

            arreglo[j + 1] = clave;
            pasos.Add($"Insertar {clave} en posición {j + 1} → [{string.Join(", ", arreglo)}]");
        }

        pasos.Add($"Arreglo ordenado:  [{string.Join(", ", arreglo)}]");
        return pasos;
    }

    /// <summary>
    /// Genera un arreglo aleatorio de enteros.
    /// </summary>
    public int[] GenerarArregloAleatorio(int cantidad, int min = 1, int max = 100)
    {
        var random = new Random();
        return Enumerable.Range(0, cantidad).Select(_ => random.Next(min, max + 1)).ToArray();
    }
}
