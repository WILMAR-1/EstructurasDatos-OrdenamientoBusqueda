namespace AlgoritmosApp.Services;

/// <summary>
/// Implementación genérica de algoritmos de ordenamiento para cualquier tipo que implemente IComparable.
/// </summary>
public class GenericOrdenamientoService<T> where T : IComparable<T>
{
    /// <summary>
    /// Ordenamiento Bubble Sort genérico.
    /// </summary>
    public void BubbleSort(T[] arreglo)
    {
        int n = arreglo.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool huboIntercambio = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arreglo[j].CompareTo(arreglo[j + 1]) > 0)
                {
                    (arreglo[j], arreglo[j + 1]) = (arreglo[j + 1], arreglo[j]);
                    huboIntercambio = true;
                }
            }
            if (!huboIntercambio) break;
        }
    }

    /// <summary>
    /// Ordenamiento QuickSort genérico.
    /// </summary>
    public void QuickSort(T[] arreglo)
    {
        QuickSortRecursivo(arreglo, 0, arreglo.Length - 1);
    }

    private void QuickSortRecursivo(T[] arreglo, int inicio, int fin)
    {
        if (inicio >= fin) return;

        T pivote = arreglo[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            if (arreglo[j].CompareTo(pivote) <= 0)
            {
                i++;
                (arreglo[i], arreglo[j]) = (arreglo[j], arreglo[i]);
            }
        }

        (arreglo[i + 1], arreglo[fin]) = (arreglo[fin], arreglo[i + 1]);
        int posicionPivote = i + 1;

        QuickSortRecursivo(arreglo, inicio, posicionPivote - 1);
        QuickSortRecursivo(arreglo, posicionPivote + 1, fin);
    }

    /// <summary>
    /// Genera una lista de personas aleatorias para demostración.
    /// </summary>
    public static T[] ConvertirListaAArreglo(List<T> lista)
    {
        return lista.ToArray();
    }
}
