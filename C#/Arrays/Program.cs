/// =============================================================
/// LECCIÓN: ARRAYS EN C#
/// Conceptos: Declarar, inicializar, recorrer, multidimensional,
///            jagged, métodos de Array, pasar a funciones
/// =============================================================

class Arrays
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. DECLARAR E INICIALIZAR
        // ==========================================
        Console.WriteLine("=== DECLARACIÓN ===\n");

        // Forma 1: Declarar tamaño y luego asignar valores
        int[] edades = new int[4];
        edades[0] = 25;
        edades[1] = 30;
        edades[2] = 18;
        edades[3] = 45;

        // Forma 2: Inicializar con valores directamente
        string[] nombres = { "Ana", "Luis", "Marta", "Pedro" };

        // Forma 3: Con new explícito
        double[] precios = new double[] { 9.99, 24.50, 3.75, 15.00 };

        // Forma 4: Con var (el tipo se infiere)
        var colores = new[] { "Rojo", "Verde", "Azul" };

        Console.WriteLine($"Tipo de colores: {colores.GetType().Name}");    // String[]
        Console.WriteLine($"Tamaño de edades: {edades.Length}");             // 4

        // ==========================================
        // 2. ACCEDER A ELEMENTOS
        // ==========================================
        Console.WriteLine("\n=== ACCESO ===\n");

        Console.WriteLine($"Primer nombre: {nombres[0]}");        // Ana
        Console.WriteLine($"Último nombre: {nombres[^1]}");       // Pedro (desde el final)
        Console.WriteLine($"Penúltimo: {nombres[^2]}");           // Marta

        // Rango (subarray) - C# 8+
        string[] primerosDos = nombres[..2];                       // Ana, Luis
        string[] ultimosDos = nombres[2..];                        // Marta, Pedro
        string[] medio = nombres[1..3];                            // Luis, Marta

        Console.Write("Rango [1..3]: ");
        foreach (string n in medio) Console.Write($"{n} ");
        Console.WriteLine();

        // ==========================================
        // 3. RECORRER ARRAYS
        // ==========================================
        Console.WriteLine("\n=== RECORRER ===\n");

        // Con for (cuando necesitas el índice)
        Console.WriteLine("Con for:");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"  [{i}] {nombres[i]} - {edades[i]} años");
        }

        // Con foreach (solo lectura, más limpio)
        Console.WriteLine("\nCon foreach:");
        foreach (string nombre in nombres)
        {
            Console.Write($"  {nombre}");
        }
        Console.WriteLine();

        // ==========================================
        // 4. MODIFICAR ARRAYS
        // ==========================================
        Console.WriteLine("\n=== MODIFICAR ===\n");

        Console.Write("Original: ");
        ImprimirArray(edades);

        // Multiplicar cada elemento por 10
        for (int i = 0; i < edades.Length; i++)
        {
            edades[i] *= 10;
        }

        Console.Write("×10:      ");
        ImprimirArray(edades);

        // ==========================================
        // 5. MÉTODOS DE LA CLASE Array
        // ==========================================
        Console.WriteLine("\n=== MÉTODOS DE Array ===\n");

        int[] numeros = { 64, 25, 12, 22, 11, 90, 47 };

        Console.Write("Original: ");
        ImprimirArray(numeros);

        // Ordenar
        Array.Sort(numeros);
        Console.Write("Sort:     ");
        ImprimirArray(numeros);

        // Invertir
        Array.Reverse(numeros);
        Console.Write("Reverse:  ");
        ImprimirArray(numeros);

        // Buscar
        int pos = Array.IndexOf(numeros, 25);
        Console.WriteLine($"\nIndexOf(25): posición {pos}");

        // Existe
        bool existe = Array.Exists(numeros, n => n > 50);
        Console.WriteLine($"¿Existe alguno >50? {existe}");

        // Encontrar
        int primero = Array.Find(numeros, n => n > 50);
        Console.WriteLine($"Primer >50: {primero}");

        int[] todos = Array.FindAll(numeros, n => n > 20);
        Console.Write($"Todos >20: ");
        ImprimirArray(todos);

        // Limpiar (pone a 0)
        int[] copia = (int[])numeros.Clone();
        Array.Clear(copia, 0, 3);   // Limpia las 3 primeras posiciones
        Console.Write("Clear(0,3): ");
        ImprimirArray(copia);

        // Copiar a otro array
        int[] destino = new int[3];
        Array.Copy(numeros, destino, 3);   // Copia los 3 primeros
        Console.Write("Copy(3):   ");
        ImprimirArray(destino);

        // Redimensionar (crea nuevo array internamente)
        Array.Resize(ref destino, 5);      // Amplía a 5 (nuevos = 0)
        Console.Write("Resize(5): ");
        ImprimirArray(destino);

        // ==========================================
        // 6. ARRAY MULTIDIMENSIONAL (Matrices)
        // ==========================================
        Console.WriteLine("\n=== ARRAY 2D (MATRIZ) ===\n");

        // Matriz 3×3
        int[,] matriz = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        Console.WriteLine($"Filas: {matriz.GetLength(0)}, Columnas: {matriz.GetLength(1)}");
        Console.WriteLine($"Elemento [1,2]: {matriz[1, 2]}");  // 6

        // Recorrer matriz
        Console.WriteLine("\nMatriz:");
        for (int fila = 0; fila < matriz.GetLength(0); fila++)
        {
            Console.Write("  ");
            for (int col = 0; col < matriz.GetLength(1); col++)
            {
                Console.Write($"{matriz[fila, col],4}");
            }
            Console.WriteLine();
        }

        // ==========================================
        // 7. JAGGED ARRAY (array de arrays)
        // ==========================================
        Console.WriteLine("\n=== JAGGED ARRAY ===\n");

        // Cada fila puede tener distinto tamaño
        int[][] jagged = new int[3][];
        jagged[0] = new int[] { 1, 2 };
        jagged[1] = new int[] { 3, 4, 5, 6 };
        jagged[2] = new int[] { 7 };

        for (int f = 0; f < jagged.Length; f++)
        {
            Console.Write($"  Fila {f} ({jagged[f].Length} elementos): ");
            foreach (int val in jagged[f])
            {
                Console.Write($"{val} ");
            }
            Console.WriteLine();
        }

        // ==========================================
        // 8. PASAR ARRAYS A FUNCIONES
        // ==========================================
        Console.WriteLine("\n=== ARRAYS EN FUNCIONES ===\n");

        int[] datos = { 10, 20, 30, 40, 50 };

        Console.Write("Datos:   ");
        ImprimirArray(datos);
        Console.WriteLine($"Suma:    {Sumar(datos)}");
        Console.WriteLine($"Media:   {Media(datos):F2}");
        Console.WriteLine($"Máximo:  {Maximo(datos)}");
        Console.WriteLine($"Mínimo:  {Minimo(datos)}");

        // ==========================================
        // 9. CREAR ARRAY POR CONSOLA
        // ==========================================
        Console.WriteLine("\n=== ARRAY DESDE CONSOLA ===\n");

        Console.Write("¿Cuántos elementos quieres? ");
        int cantidad = int.Parse(Console.ReadLine() ?? "3");
        int[] manual = new int[cantidad];

        for (int idx = 0; idx < cantidad; idx++)
        {
            Console.Write($"  Elemento [{idx}]: ");
            manual[idx] = int.Parse(Console.ReadLine() ?? "0");
        }

        Console.Write("\nTu array: ");
        ImprimirArray(manual);
        Array.Sort(manual);
        Console.Write("Ordenado: ");
        ImprimirArray(manual);
    }

    // ---------- FUNCIONES AUXILIARES ----------

    static void ImprimirArray(int[] arr)
    {
        Console.WriteLine($"[{string.Join(", ", arr)}]");
    }

    static int Sumar(int[] arr)
    {
        int total = 0;
        foreach (int n in arr) total += n;
        return total;
    }

    static double Media(int[] arr)
    {
        return (double)Sumar(arr) / arr.Length;
    }

    static int Maximo(int[] arr)
    {
        int max = arr[0];
        foreach (int n in arr)
            if (n > max) max = n;
        return max;
    }

    static int Minimo(int[] arr)
    {
        int min = arr[0];
        foreach (int n in arr)
            if (n < min) min = n;
        return min;
    }
}