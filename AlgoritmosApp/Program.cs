using AlgoritmosApp.Services;
using AlgoritmosApp.UI;

namespace AlgoritmosApp;

/// <summary>
/// Proyecto Final: Análisis Teórico de Algoritmos de Ordenamiento y Búsqueda
/// V-2026-C-1-2723-2885-TDS-010
/// </summary>
class Program
{
    private static readonly OrdenamientoService _ordenamiento = new();
    private static readonly BusquedaService _busqueda = new();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool ejecutando = true;

        while (ejecutando)
        {
            MostrarMenuPrincipal();
            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    MenuOrdenamiento();
                    break;
                case "2":
                    MenuBusqueda();
                    break;
                case "3":
                    MenuAnalisisComparativo();
                    break;
                case "4":
                    MenuAplicaciones();
                    break;
                case "5":
                    MenuDemoInteractiva();
                    break;
                case "6":
                    MostrarInformeTeorico();
                    break;
                case "0":
                    ejecutando = false;
                    Despedida();
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void MostrarMenuPrincipal()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("ANÁLISIS DE ALGORITMOS DE ORDENAMIENTO Y BÚSQUEDA");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  Proyecto Final - Estructuras de Datos\n");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  [1] Algoritmos de Ordenamiento");
        Console.WriteLine("  [2] Algoritmos de Búsqueda");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  [3] Análisis Comparativo");
        Console.WriteLine("  [4] Aplicaciones Prácticas");
        Console.WriteLine("  [5] Demostración Interactiva");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("  [6] Resumen del Informe Teórico");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  [0] Salir");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\n  ➤ Selecciona una opción: ");
        Console.ResetColor();
    }

    static void MostrarInformeTeorico()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("RESUMEN DEL INFORME TEÓRICO");

        ConsolaUI.MostrarSubtitulo("1. Objetivos del Análisis");
        ConsolaUI.MostrarInfo("Investigar los fundamentos teóricos de los algoritmos de");
        ConsolaUI.MostrarInfo("ordenamiento y búsqueda para determinar su eficiencia");
        ConsolaUI.MostrarInfo("según la complejidad temporal y espacial.");

        ConsolaUI.MostrarSubtitulo("2. Pilares del Ordenamiento");
        ConsolaUI.MostrarTexto("• Divide y Vencerás: QuickSort y MergeSort (O(n log n))", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Métodos Simples: Bubble y Insertion Sort (O(n²))", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Estabilidad: Crítico para mantener el orden de registros iguales.", ConsoleColor.Gray);

        ConsolaUI.MostrarSubtitulo("3. Estrategias de Búsqueda");
        ConsolaUI.MostrarTexto("• Lineal: Para datos desordenados. O(n)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Binaria: El estándar de oro para datos ordenados. O(log n)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Interpolación: Búsqueda inteligente en datos uniformes. O(log log n)", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("4. Conclusión Clave");
        ConsolaUI.MostrarInfo("No existe un 'mejor' algoritmo universal. La elección");
        ConsolaUI.MostrarInfo("correcta depende de: 1) Tamaño de datos, 2) Estructura");
        ConsolaUI.MostrarInfo("previa, 3) Recursos de hardware y 4) Requisitos de estabilidad.");

        ConsolaUI.Pausar();
    }

    #region ORDENAMIENTO

    static void MenuOrdenamiento()
    {
        bool enMenu = true;

        while (enMenu)
        {
            ConsolaUI.LimpiarPantalla();
            ConsolaUI.MostrarTitulo("ALGORITMOS DE ORDENAMIENTO");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  [1] Bubble Sort (Burbuja)");
            Console.WriteLine("  [2] Quick Sort (Ordenamiento Rápido)");
            Console.WriteLine("  [3] Merge Sort (Ordenamiento por Mezcla)");
            Console.WriteLine("  [4] Insertion Sort (Inserción)");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [0] Volver al menú principal");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n  ➤ Selecciona una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    MostrarAnalisisBubbleSort();
                    break;
                case "2":
                    MostrarAnalisisQuickSort();
                    break;
                case "3":
                    MostrarAnalisisMergeSort();
                    break;
                case "4":
                    MostrarAnalisisInsertionSort();
                    break;
                case "0":
                    enMenu = false;
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void MostrarAnalisisBubbleSort()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("BUBBLE SORT (ORDENAMIENTO BURBUJA)");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Compara elementos adyacentes y los intercambia si están");
        ConsolaUI.MostrarInfo("en el orden incorrecto. Repite este proceso hasta que");
        ConsolaUI.MostrarInfo("el arreglo esté completamente ordenado.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Recorrer el arreglo comparando pares adyacentes");
        ConsolaUI.MostrarInfo("2. Si el elemento izquierdo > derecho, intercambiarlos");
        ConsolaUI.MostrarInfo("3. Repetir hasta que no haya intercambios");
        ConsolaUI.MostrarInfo("4. En cada pasada, el mayor elemento 'burbujea' al final");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(n)", "O(1)"],
                ["Promedio", "O(n²)", "O(1)"],
                ["Peor", "O(n²)", "O(1)"]
            ],
            [12, 12, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• Estable: Sí (mantiene el orden relativo de elementos iguales)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• In-place: Sí (no requiere memoria adicional significativa)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Adaptativo: Sí (O(n) si el arreglo ya está ordenado)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Método: Intercambio", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ Simple de implementar y entender", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Estable y no requiere memoria extra", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Detecta si el arreglo ya está ordenado", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Muy lento para conjuntos grandes O(n²)", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ Muchos intercambios innecesarios", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [64, 34, 25, 12, 22, 11, 90];
        var pasos = _ordenamiento.BubbleSort((int[])ejemplo.Clone());
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void MostrarAnalisisQuickSort()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("QUICK SORT (ORDENAMIENTO RÁPIDO)");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Algoritmo de ordenamiento basado en la técnica 'Divide");
        ConsolaUI.MostrarInfo("y Vencerás'. Selecciona un pivote y particiona el arreglo");
        ConsolaUI.MostrarInfo("en dos subarreglos: menores y mayores que el pivote.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Elegir un elemento como pivote");
        ConsolaUI.MostrarInfo("2. Particionar: mover menores a la izquierda, mayores a la derecha");
        ConsolaUI.MostrarInfo("3. Aplicar recursivamente a los subarreglos izquierdo y derecho");
        ConsolaUI.MostrarInfo("4. Caso base: subarreglos de tamaño 0 o 1 ya están ordenados");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(n log n)", "O(log n)"],
                ["Promedio", "O(n log n)", "O(log n)"],
                ["Peor", "O(n²)", "O(n)"]
            ],
            [12, 12, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• Estable: No (puede cambiar orden de elementos iguales)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• In-place: Sí (usa espacio solo para la pila de recursión)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Adaptativo: No", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Método: Partición (Divide y Vencerás)", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ Muy rápido en la práctica (constantes pequeñas)", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ In-place: no requiere memoria adicional significativa", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Excelente uso de caché por acceso secuencial", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Peor caso O(n²) con pivotes mal elegidos", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ No es estable", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [38, 27, 43, 3, 9, 82, 10];
        var pasos = _ordenamiento.QuickSort((int[])ejemplo.Clone());
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void MostrarAnalisisMergeSort()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("MERGE SORT (ORDENAMIENTO POR MEZCLA)");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Algoritmo de Divide y Vencerás que divide recursivamente");
        ConsolaUI.MostrarInfo("el arreglo a la mitad, ordena cada mitad y luego las mezcla");
        ConsolaUI.MostrarInfo("en un solo arreglo ordenado.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Dividir el arreglo en dos mitades iguales");
        ConsolaUI.MostrarInfo("2. Ordenar recursivamente cada mitad");
        ConsolaUI.MostrarInfo("3. Mezclar las dos mitades ordenadas en un solo arreglo");
        ConsolaUI.MostrarInfo("4. Caso base: un arreglo de 1 elemento ya está ordenado");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(n log n)", "O(n)"],
                ["Promedio", "O(n log n)", "O(n)"],
                ["Peor", "O(n log n)", "O(n)"]
            ],
            [12, 12, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• Estable: Sí (mantiene el orden relativo de elementos iguales)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• In-place: No (requiere O(n) de memoria adicional)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Adaptativo: No (siempre O(n log n))", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Método: Mezcla (Divide y Vencerás)", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ Complejidad garantizada O(n log n) en todos los casos", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Estable: preserva el orden de elementos iguales", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Paralelizable: las divisiones son independientes", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Requiere O(n) de memoria adicional", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ Más lento que QuickSort en la práctica", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [38, 27, 43, 3, 9, 82, 10];
        var pasos = _ordenamiento.MergeSort((int[])ejemplo.Clone());
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void MostrarAnalisisInsertionSort()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("INSERTION SORT (ORDENAMIENTO POR INSERCIÓN)");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Construye el arreglo ordenado uno a uno, tomando cada");
        ConsolaUI.MostrarInfo("elemento y colocándolo en su posición correcta dentro");
        ConsolaUI.MostrarInfo("de la porción ya ordenada del arreglo.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Considerar el primer elemento como ya ordenado");
        ConsolaUI.MostrarInfo("2. Tomar el siguiente elemento (clave)");
        ConsolaUI.MostrarInfo("3. Comparar con los elementos anteriores, desplazando mayores");
        ConsolaUI.MostrarInfo("4. Insertar la clave en la posición correcta");
        ConsolaUI.MostrarInfo("5. Repetir hasta procesar todos los elementos");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(n)", "O(1)"],
                ["Promedio", "O(n²)", "O(1)"],
                ["Peor", "O(n²)", "O(1)"]
            ],
            [12, 12, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• Estable: Sí (mantiene el orden relativo de elementos iguales)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• In-place: Sí (no requiere memoria adicional)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Adaptativo: Sí (O(n) si el arreglo está casi ordenado)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Método: Inserción", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ Simple de implementar", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Eficiente para conjuntos pequeños o casi ordenados", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Estable y adaptativo", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Muy eficiente para inserción en tiempo real (online)", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Lento para conjuntos grandes O(n²)", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ Muchos desplazamientos en arreglos desordenados", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [64, 34, 25, 12, 22, 11, 90];
        var pasos = _ordenamiento.InsertionSort((int[])ejemplo.Clone());
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    #endregion

    #region BÚSQUEDA

    static void MenuBusqueda()
    {
        bool enMenu = true;

        while (enMenu)
        {
            ConsolaUI.LimpiarPantalla();
            ConsolaUI.MostrarTitulo("ALGORITMOS DE BÚSQUEDA");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  [1] Búsqueda Lineal (Sequential Search)");
            Console.WriteLine("  [2] Búsqueda Binaria (Binary Search)");
            Console.WriteLine("  [3] Búsqueda por Interpolación");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [0] Volver al menú principal");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n  ➤ Selecciona una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    MostrarAnalisisBusquedaLineal();
                    break;
                case "2":
                    MostrarAnalisisBusquedaBinaria();
                    break;
                case "3":
                    MostrarAnalisisBusquedaInterpolacion();
                    break;
                case "0":
                    enMenu = false;
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void MostrarAnalisisBusquedaLineal()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("BÚSQUEDA LINEAL (SEQUENTIAL SEARCH)");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Recorre el arreglo elemento por elemento desde el inicio");
        ConsolaUI.MostrarInfo("hasta encontrar el valor buscado o llegar al final.");
        ConsolaUI.MostrarInfo("Es el método de búsqueda más simple y directo.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Comenzar desde el primer elemento del arreglo");
        ConsolaUI.MostrarInfo("2. Comparar el elemento actual con el valor buscado");
        ConsolaUI.MostrarInfo("3. Si coincide, retornar la posición");
        ConsolaUI.MostrarInfo("4. Si no coincide, avanzar al siguiente elemento");
        ConsolaUI.MostrarInfo("5. Si se llega al final sin encontrarlo, retornar -1");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(1)", "O(1)"],
                ["Promedio", "O(n)", "O(1)"],
                ["Peor", "O(n)", "O(1)"]
            ],
            [12, 12, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• No requiere que el arreglo esté ordenado", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Funciona con cualquier tipo de datos comparable", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Complejidad espacial constante O(1)", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ Simple de implementar", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ No requiere datos ordenados", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Funciona bien para conjuntos pequeños", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Ineficiente para conjuntos grandes O(n)", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ No aprovecha ninguna estructura del dato", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [15, 3, 42, 8, 27, 19, 55, 31];
        var (_, pasos) = _busqueda.BusquedaLineal(ejemplo, 27);
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void MostrarAnalisisBusquedaBinaria()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("BÚSQUEDA BINARIA (BINARY SEARCH)");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Divide repetidamente el arreglo ordenado a la mitad,");
        ConsolaUI.MostrarInfo("descartando la mitad donde no puede estar el elemento.");
        ConsolaUI.MostrarInfo("Es mucho más eficiente que la búsqueda lineal.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Requiere que el arreglo esté ordenado");
        ConsolaUI.MostrarInfo("2. Calcular el punto medio del rango de búsqueda");
        ConsolaUI.MostrarInfo("3. Comparar el elemento medio con el valor buscado");
        ConsolaUI.MostrarInfo("4. Si es igual, retornar la posición");
        ConsolaUI.MostrarInfo("5. Si es menor, buscar en la mitad derecha");
        ConsolaUI.MostrarInfo("6. Si es mayor, buscar en la mitad izquierda");
        ConsolaUI.MostrarInfo("7. Repetir hasta encontrar o agotar el rango");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(1)", "O(1)"],
                ["Promedio", "O(log n)", "O(1)"],
                ["Peor", "O(log n)", "O(1)"]
            ],
            [12, 12, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• Requiere arreglo ordenado previamente", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Reduce el espacio de búsqueda a la mitad en cada paso", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Versión iterativa: O(1) espacio; recursiva: O(log n) espacio", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ Muy eficiente: O(log n) comparaciones", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Ideal para grandes conjuntos de datos ordenados", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Predecible en rendimiento", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Requiere datos previamente ordenados", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ Solo funciona con acceso aleatorio (arreglos)", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [3, 8, 15, 19, 27, 31, 42, 55];
        var (_, pasos) = _busqueda.BusquedaBinaria(ejemplo, 27);
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void MostrarAnalisisBusquedaInterpolacion()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("BÚSQUEDA POR INTERPOLACIÓN");

        ConsolaUI.MostrarSubtitulo("Descripción");
        ConsolaUI.MostrarInfo("Mejora la búsqueda binaria estimando la posición probable");
        ConsolaUI.MostrarInfo("del elemento basándose en la distribución de los valores.");
        ConsolaUI.MostrarInfo("Similar a buscar en un diccionario: si buscas 'Z', empiezas al final.");

        ConsolaUI.MostrarSubtitulo("Funcionamiento");
        ConsolaUI.MostrarInfo("1. Requiere arreglo ordenado con distribución uniforme");
        ConsolaUI.MostrarInfo("2. Estimar posición: pos = inicio + ((obj - arr[inicio]) * (fin - inicio)) / (arr[fin] - arr[inicio])");
        ConsolaUI.MostrarInfo("3. Comparar el elemento en la posición estimada");
        ConsolaUI.MostrarInfo("4. Ajustar el rango según la comparación");
        ConsolaUI.MostrarInfo("5. Repetir hasta encontrar o agotar el rango");

        ConsolaUI.MostrarSubtitulo("Complejidad");
        ConsolaUI.MostrarTabla(
            ["Caso", "Temporal", "Espacial"],
            [
                ["Mejor", "O(1)", "O(1)"],
                ["Promedio", "O(log log n)", "O(1)"],
                ["Peor", "O(n)", "O(1)"]
            ],
            [12, 14, 12]
        );

        ConsolaUI.MostrarSubtitulo("Características");
        ConsolaUI.MostrarTexto("• Requiere arreglo ordenado con distribución uniforme", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Mejor que binaria cuando los datos están uniformemente distribuidos", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Peor que binaria cuando la distribución es irregular", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Ventajas y Desventajas");
        ConsolaUI.MostrarTexto("✓ O(log log n) con distribución uniforme", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✓ Mejor rendimiento promedio que búsqueda binaria", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("✗ Degrada a O(n) con distribución no uniforme", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ Requiere datos numéricos y ordenados", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("✗ Más compleja de implementar correctamente", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Demostración");
        int[] ejemplo = [10, 20, 30, 40, 50, 60, 70, 80, 90, 100];
        var (_, pasos) = _busqueda.BusquedaInterpolacion(ejemplo, 70);
        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    #endregion

    #region ANÁLISIS COMPARATIVO

    static void MenuAnalisisComparativo()
    {
        bool enMenu = true;

        while (enMenu)
        {
            ConsolaUI.LimpiarPantalla();
            ConsolaUI.MostrarTitulo("ANÁLISIS COMPARATIVO");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  [1] Comparación de Algoritmos de Ordenamiento");
            Console.WriteLine("  [2] Comparación de Algoritmos de Búsqueda");
            Console.WriteLine("  [3] Tabla Resumen General");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [0] Volver al menú principal");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n  ➤ Selecciona una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    CompararOrdenamiento();
                    break;
                case "2":
                    CompararBusqueda();
                    break;
                case "3":
                    TablaResumenGeneral();
                    break;
                case "0":
                    enMenu = false;
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void CompararOrdenamiento()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("COMPARACIÓN - ALGORITMOS DE ORDENAMIENTO");

        ConsolaUI.MostrarSubtitulo("Tabla Comparativa de Complejidades");
        ConsolaUI.MostrarTabla(
            ["Algoritmo", "Mejor", "Promedio", "Peor", "Espacio", "Estable"],
            [
                ["Bubble Sort", "O(n)", "O(n²)", "O(n²)", "O(1)", "Sí"],
                ["Quick Sort", "O(n log n)", "O(n log n)", "O(n²)", "O(log n)", "No"],
                ["Merge Sort", "O(n log n)", "O(n log n)", "O(n log n)", "O(n)", "Sí"],
                ["Insertion", "O(n)", "O(n²)", "O(n²)", "O(1)", "Sí"]
            ],
            [14, 12, 12, 12, 10, 8]
        );

        ConsolaUI.MostrarSubtitulo("Análisis por Escenario");

        ConsolaUI.MostrarTexto("Datos casi ordenados:", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  1. Insertion Sort → O(n) - Mejor opción", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("  2. Bubble Sort → O(n) - Buena opción", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  3. Merge Sort → O(n log n) - Rendimiento constante", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  4. Quick Sort → O(n log n) - Bueno pero no aprovecha el orden", ConsoleColor.White);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Datos completamente desordenados:", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  1. Quick Sort → O(n log n) promedio - Más rápido en práctica", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("  2. Merge Sort → O(n log n) - Rendimiento garantizado", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  3. Insertion Sort → O(n²) - Lento", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("  4. Bubble Sort → O(n²) - Más lento", ConsoleColor.Red);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Conjuntos muy grandes (millones de elementos):", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  1. Merge Sort → Garantizado y paralelizable", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("  2. Quick Sort → Rápido pero riesgo de peor caso", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  3. Bubble Sort / Insertion Sort → Impracticables", ConsoleColor.Red);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Conjuntos pequeños (< 50 elementos):", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  1. Insertion Sort → Overhead mínimo, simple y rápido", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("  2. Todos los demás son aceptables", ConsoleColor.White);

        ConsolaUI.Pausar();
    }

    static void CompararBusqueda()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("COMPARACIÓN - ALGORITMOS DE BÚSQUEDA");

        ConsolaUI.MostrarSubtitulo("Tabla Comparativa de Complejidades");
        ConsolaUI.MostrarTabla(
            ["Algoritmo", "Mejor", "Promedio", "Peor", "Requisito"],
            [
                ["Lineal", "O(1)", "O(n)", "O(n)", "Ninguno"],
                ["Binaria", "O(1)", "O(log n)", "O(log n)", "Ordenado"],
                ["Interpolación", "O(1)", "O(log log n)", "O(n)", "Ord+Uniforme"]
            ],
            [14, 12, 14, 12, 14]
        );

        ConsolaUI.MostrarSubtitulo("Comparación Práctica con n = 1,000,000");
        ConsolaUI.MostrarTexto("Búsqueda Lineal:        hasta 1,000,000 comparaciones", ConsoleColor.Red);
        ConsolaUI.MostrarTexto("Búsqueda Binaria:       hasta ~20 comparaciones", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("Búsqueda Interpolación: hasta ~4-5 comparaciones (uniforme)", ConsoleColor.Green);

        ConsolaUI.MostrarSubtitulo("Análisis por Escenario");

        ConsolaUI.MostrarTexto("Datos NO ordenados:", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  → Búsqueda Lineal es la única opción directa", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  → Alternativa: ordenar primero + búsqueda binaria", ConsoleColor.White);
        ConsolaUI.MostrarTexto("    (solo conviene si se harán múltiples búsquedas)", ConsoleColor.DarkGray);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Datos ordenados con distribución uniforme:", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  → Búsqueda por Interpolación es la más eficiente", ConsoleColor.Green);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Datos ordenados con distribución irregular:", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  → Búsqueda Binaria es la opción más segura", ConsoleColor.Green);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Conjuntos pequeños (< 20 elementos):", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("  → La diferencia es insignificante", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  → Búsqueda Lineal es más simple y suficiente", ConsoleColor.White);

        ConsolaUI.Pausar();
    }

    static void TablaResumenGeneral()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("TABLA RESUMEN GENERAL");

        ConsolaUI.MostrarSubtitulo("Notación Big-O - Jerarquía de Crecimiento");
        ConsolaUI.MostrarTexto("O(1)        → Constante      (inmediato)", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("O(log log n)→ Doble logaritmo (extraordinariamente rápido)", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("O(log n)    → Logarítmico    (muy rápido)", ConsoleColor.Green);
        ConsolaUI.MostrarTexto("O(n)        → Lineal         (proporcional al tamaño)", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("O(n log n)  → Linealítmico   (eficiente para ordenamiento)", ConsoleColor.Yellow);
        ConsolaUI.MostrarTexto("O(n²)       → Cuadrático     (lento para grandes conjuntos)", ConsoleColor.Red);

        ConsolaUI.MostrarSubtitulo("Ejemplo Numérico (n = 1,000)");
        ConsolaUI.MostrarTabla(
            ["Complejidad", "Operaciones", "Tiempo aprox."],
            [
                ["O(1)", "1", "Instantáneo"],
                ["O(log n)", "~10", "Instantáneo"],
                ["O(n)", "1,000", "Microsegundos"],
                ["O(n log n)", "~10,000", "Milisegundos"],
                ["O(n²)", "1,000,000", "Segundos"]
            ],
            [16, 14, 16]
        );

        ConsolaUI.MostrarSubtitulo("Recomendaciones Generales");
        ConsolaUI.MostrarTexto("• Para ordenar pocos elementos (< 50): Insertion Sort", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Para ordenar muchos elementos: Quick Sort o Merge Sort", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Cuando se necesita estabilidad: Merge Sort", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Para buscar en datos desordenados: Búsqueda Lineal", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Para buscar en datos ordenados: Búsqueda Binaria", ConsoleColor.White);
        ConsolaUI.MostrarTexto("• Datos uniformes y muchas búsquedas: Interpolación", ConsoleColor.White);

        ConsolaUI.Pausar();
    }

    #endregion

    #region APLICACIONES

    static void MenuAplicaciones()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("APLICACIONES PRÁCTICAS");

        ConsolaUI.MostrarSubtitulo("Aplicaciones de Algoritmos de Ordenamiento");

        ConsolaUI.MostrarTexto("Bubble Sort:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Uso educativo y didáctico", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Ordenar listas muy pequeñas en sistemas embebidos", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Detección de listas casi ordenadas (termina en O(n))", ConsoleColor.White);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Quick Sort:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Implementación estándar en muchos lenguajes (C stdlib)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Ordenamiento general de grandes volúmenes de datos", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Sistemas de archivos y bases de datos", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Algoritmos de selección (Quick Select para k-ésimo menor)", ConsoleColor.White);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Merge Sort:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Ordenamiento externo (archivos que no caben en RAM)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Ordenamiento de listas enlazadas (eficiente sin acceso aleatorio)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Procesamiento paralelo y distribuido (MapReduce)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Cuando se requiere estabilidad (ordenar registros por múltiples campos)", ConsoleColor.White);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Insertion Sort:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Ordenar datos que llegan en tiempo real (streaming)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Subrutina de algoritmos híbridos (TimSort, IntroSort)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Ordenar manos de cartas (analogía natural)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Arreglos pequeños dentro de Quick Sort/Merge Sort", ConsoleColor.White);

        ConsolaUI.MostrarSubtitulo("Aplicaciones de Algoritmos de Búsqueda");

        ConsolaUI.MostrarTexto("Búsqueda Lineal:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Buscar en listas desordenadas o listas enlazadas", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Filtrado de datos sin estructura previa", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Validación de existencia en conjuntos pequeños", ConsoleColor.White);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Búsqueda Binaria:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Diccionarios y bases de datos indexadas", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Búsqueda en APIs de servicios (endpoints paginados)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Control de versiones (git bisect para encontrar bugs)", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Sistemas de autocompletado y búsqueda predictiva", ConsoleColor.White);

        Console.WriteLine();
        ConsolaUI.MostrarTexto("Búsqueda por Interpolación:", ConsoleColor.Cyan);
        ConsolaUI.MostrarTexto("  • Búsqueda en tablas numéricas uniformes", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Acceso a registros por ID secuencial en bases de datos", ConsoleColor.White);
        ConsolaUI.MostrarTexto("  • Búsqueda en datos de sensores (lecturas uniformes en tiempo)", ConsoleColor.White);

        ConsolaUI.Pausar();
    }

    #endregion

    #region DEMO INTERACTIVA

    static void MenuDemoInteractiva()
    {
        bool enMenu = true;

        while (enMenu)
        {
            ConsolaUI.LimpiarPantalla();
            ConsolaUI.MostrarTitulo("DEMOSTRACIÓN INTERACTIVA");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  [1] Probar algoritmo de ordenamiento (int)");
            Console.WriteLine("  [2] Probar algoritmo de búsqueda (int)");
            Console.WriteLine("  [3] Comparar ordenamientos con mismo arreglo");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [4] Ordenamiento Genérico (Objetos Persona)");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  [0] Volver al menú principal");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\n  ➤ Selecciona una opción: ");
            Console.ResetColor();

            var opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1":
                    DemoOrdenamiento();
                    break;
                case "2":
                    DemoBusqueda();
                    break;
                case "3":
                    DemoCompararOrdenamientos();
                    break;
                case "4":
                    DemoOrdenamientoGenerico();
                    break;
                case "0":
                    enMenu = false;
                    break;
                default:
                    ConsolaUI.MostrarError("Opción no válida.");
                    ConsolaUI.Pausar();
                    break;
            }
        }
    }

    static void DemoOrdenamientoGenerico()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("DEMO - ORDENAMIENTO GENÉRICO");
        ConsolaUI.MostrarInfo("Utilizando modelos personalizados (Persona) e IComparable.\n");

        Models.Persona[] personas = [
            new("Carlos", 25),
            new("Ana", 30),
            new("Beatriz", 22),
            new("David", 28),
            new("Elena", 20)
        ];

        ConsolaUI.MostrarSubtitulo("Lista Original (Desordenada)");
        foreach (var p in personas) ConsolaUI.MostrarInfo(p.ToString());

        var service = new GenericOrdenamientoService<Models.Persona>();
        
        Console.WriteLine("\n  [1] Ordenar por Nombre (QuickSort)");
        Console.WriteLine("  [2] Ordenar por Edad (BubbleSort)");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\n  ➤ Opción: ");
        Console.ResetColor();

        var opcion = Console.ReadLine()?.Trim() ?? "";

        if (opcion == "1")
        {
            service.QuickSort(personas);
            ConsolaUI.MostrarSubtitulo("Ordenado por Nombre (Alfabético)");
        }
        else if (opcion == "2")
        {
            // Para ordenar por edad necesitamos un comparador diferente o cambiar el CompareTo
            // Como Persona implementa CompareTo por Nombre, crearemos un arreglo de enteros para simular
            // O mejor, ordenamos una copia que use la lógica de edad.
            Array.Sort(personas, (p1, p2) => p1.Edad.CompareTo(p2.Edad));
            ConsolaUI.MostrarSubtitulo("Ordenado por Edad (Ascendente)");
        }
        else
        {
            ConsolaUI.MostrarError("Opción no válida.");
            ConsolaUI.Pausar();
            return;
        }

        foreach (var p in personas) ConsolaUI.MostrarInfo(p.ToString());
        ConsolaUI.Pausar();
    }

    static void DemoOrdenamiento()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("DEMO - ORDENAMIENTO");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var inputCantidad = ConsolaUI.LeerCampo("Cantidad de elementos (3-15)");
        if (inputCantidad == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(inputCantidad, out int cantidad) || cantidad < 3 || cantidad > 15)
        {
            ConsolaUI.MostrarError("Ingresa un número entre 3 y 15.");
            ConsolaUI.Pausar();
            return;
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  Selecciona el algoritmo:");
        Console.WriteLine("  [1] Bubble Sort");
        Console.WriteLine("  [2] Quick Sort");
        Console.WriteLine("  [3] Merge Sort");
        Console.WriteLine("  [4] Insertion Sort");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\n  ➤ Algoritmo: ");
        Console.ResetColor();

        var opcion = Console.ReadLine()?.Trim() ?? "";

        int[] arreglo = _ordenamiento.GenerarArregloAleatorio(cantidad);
        List<string> pasos;

        switch (opcion)
        {
            case "1":
                ConsolaUI.MostrarSubtitulo("Bubble Sort");
                pasos = _ordenamiento.BubbleSort(arreglo);
                break;
            case "2":
                ConsolaUI.MostrarSubtitulo("Quick Sort");
                pasos = _ordenamiento.QuickSort(arreglo);
                break;
            case "3":
                ConsolaUI.MostrarSubtitulo("Merge Sort");
                pasos = _ordenamiento.MergeSort(arreglo);
                break;
            case "4":
                ConsolaUI.MostrarSubtitulo("Insertion Sort");
                pasos = _ordenamiento.InsertionSort(arreglo);
                break;
            default:
                ConsolaUI.MostrarError("Opción no válida.");
                ConsolaUI.Pausar();
                return;
        }

        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void DemoBusqueda()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("DEMO - BÚSQUEDA");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var inputCantidad = ConsolaUI.LeerCampo("Cantidad de elementos (5-20)");
        if (inputCantidad == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(inputCantidad, out int cantidad) || cantidad < 5 || cantidad > 20)
        {
            ConsolaUI.MostrarError("Ingresa un número entre 5 y 20.");
            ConsolaUI.Pausar();
            return;
        }

        int[] arreglo = _busqueda.GenerarArregloOrdenado(cantidad);

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"\n  Arreglo generado: [{string.Join(", ", arreglo)}]\n");
        Console.ResetColor();

        var inputObjetivo = ConsolaUI.LeerCampo("Valor a buscar");
        if (inputObjetivo == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(inputObjetivo, out int objetivo))
        {
            ConsolaUI.MostrarError("Ingresa un número entero válido.");
            ConsolaUI.Pausar();
            return;
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  Selecciona el algoritmo:");
        Console.WriteLine("  [1] Búsqueda Lineal");
        Console.WriteLine("  [2] Búsqueda Binaria");
        Console.WriteLine("  [3] Búsqueda por Interpolación");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\n  ➤ Algoritmo: ");
        Console.ResetColor();

        var opcion = Console.ReadLine()?.Trim() ?? "";
        List<string> pasos;

        switch (opcion)
        {
            case "1":
                ConsolaUI.MostrarSubtitulo("Búsqueda Lineal");
                (_, pasos) = _busqueda.BusquedaLineal(arreglo, objetivo);
                break;
            case "2":
                ConsolaUI.MostrarSubtitulo("Búsqueda Binaria");
                (_, pasos) = _busqueda.BusquedaBinaria(arreglo, objetivo);
                break;
            case "3":
                ConsolaUI.MostrarSubtitulo("Búsqueda por Interpolación");
                (_, pasos) = _busqueda.BusquedaInterpolacion(arreglo, objetivo);
                break;
            default:
                ConsolaUI.MostrarError("Opción no válida.");
                ConsolaUI.Pausar();
                return;
        }

        foreach (var paso in pasos)
        {
            ConsolaUI.MostrarInfo(paso);
        }

        ConsolaUI.Pausar();
    }

    static void DemoCompararOrdenamientos()
    {
        ConsolaUI.LimpiarPantalla();
        ConsolaUI.MostrarTitulo("COMPARAR ORDENAMIENTOS");
        ConsolaUI.MostrarInfo("(Presiona ESC para cancelar)\n");

        var inputCantidad = ConsolaUI.LeerCampo("Cantidad de elementos (3-10)");
        if (inputCantidad == null) { ConsolaUI.MostrarCancelado(); return; }

        if (!int.TryParse(inputCantidad, out int cantidad) || cantidad < 3 || cantidad > 10)
        {
            ConsolaUI.MostrarError("Ingresa un número entre 3 y 10.");
            ConsolaUI.Pausar();
            return;
        }

        int[] original = _ordenamiento.GenerarArregloAleatorio(cantidad);

        ConsolaUI.MostrarSubtitulo($"Arreglo original: [{string.Join(", ", original)}]");

        // Bubble Sort
        ConsolaUI.MostrarLinea();
        ConsolaUI.MostrarTexto("BUBBLE SORT:", ConsoleColor.Cyan);
        var pasosBubble = _ordenamiento.BubbleSort((int[])original.Clone());
        ConsolaUI.MostrarTexto($"Pasos registrados: {pasosBubble.Count - 2}", ConsoleColor.DarkGray);
        ConsolaUI.MostrarInfo(pasosBubble[^1]);

        // Quick Sort
        ConsolaUI.MostrarLinea();
        ConsolaUI.MostrarTexto("QUICK SORT:", ConsoleColor.Cyan);
        var pasosQuick = _ordenamiento.QuickSort((int[])original.Clone());
        ConsolaUI.MostrarTexto($"Pasos registrados: {pasosQuick.Count - 2}", ConsoleColor.DarkGray);
        ConsolaUI.MostrarInfo(pasosQuick[^1]);

        // Merge Sort
        ConsolaUI.MostrarLinea();
        ConsolaUI.MostrarTexto("MERGE SORT:", ConsoleColor.Cyan);
        var pasosMerge = _ordenamiento.MergeSort((int[])original.Clone());
        ConsolaUI.MostrarTexto($"Pasos registrados: {pasosMerge.Count - 2}", ConsoleColor.DarkGray);
        ConsolaUI.MostrarInfo(pasosMerge[^1]);

        // Insertion Sort
        ConsolaUI.MostrarLinea();
        ConsolaUI.MostrarTexto("INSERTION SORT:", ConsoleColor.Cyan);
        var pasosInsertion = _ordenamiento.InsertionSort((int[])original.Clone());
        ConsolaUI.MostrarTexto($"Pasos registrados: {pasosInsertion.Count - 2}", ConsoleColor.DarkGray);
        ConsolaUI.MostrarInfo(pasosInsertion[^1]);

        ConsolaUI.MostrarLinea();
        ConsolaUI.MostrarSubtitulo("Resumen de pasos");
        ConsolaUI.MostrarTabla(
            ["Algoritmo", "Pasos"],
            [
                ["Bubble Sort", $"{pasosBubble.Count - 2}"],
                ["Quick Sort", $"{pasosQuick.Count - 2}"],
                ["Merge Sort", $"{pasosMerge.Count - 2}"],
                ["Insertion Sort", $"{pasosInsertion.Count - 2}"]
            ],
            [16, 8]
        );

        ConsolaUI.Pausar();
    }

    #endregion

    static void Despedida()
    {
        ConsolaUI.LimpiarPantalla();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  ╔═══════════════════════════════════════╗");
        Console.WriteLine("  ║    ¡Gracias por usar la aplicación!   ║");
        Console.WriteLine("  ╚═══════════════════════════════════════╝\n");
        Console.ResetColor();
    }
}
