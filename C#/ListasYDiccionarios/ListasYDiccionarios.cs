/// ==================================================================
/// LECCIÓN: LISTAS Y DICCIONARIOS EN C#
/// Conceptos: List<T>, Dictionary<K,V>, Queue, Stack, operaciones
/// ==================================================================

class ListasYDiccionarios
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. LIST<T> - Lista dinámica (como ArrayList)
        // ==========================================
        Console.WriteLine("=== LIST<T> ===\n");

        List<string> frutas = new List<string>();

        // Añadir elementos
        frutas.Add("Manzana");
        frutas.Add("Plátano");
        frutas.Add("Naranja");
        frutas.AddRange(new[] { "Fresa", "Kiwi", "Mango" });

        // Recorrer
        foreach (string fruta in frutas)
        {
            Console.Write($"{fruta}  ");
        }
        Console.WriteLine();

        // Acceder por índice
        Console.WriteLine($"Primera fruta: {frutas[0]}");
        Console.WriteLine($"Última fruta: {frutas[^1]}");    // Índice desde el final

        // Buscar
        Console.WriteLine($"¿Contiene 'Kiwi'? {frutas.Contains("Kiwi")}");
        Console.WriteLine($"Posición de 'Naranja': {frutas.IndexOf("Naranja")}");

        // Insertar en posición específica
        frutas.Insert(1, "Sandía");

        // Eliminar
        frutas.Remove("Plátano");       // Por valor
        frutas.RemoveAt(0);             // Por índice

        // Ordenar
        frutas.Sort();
        Console.Write("Ordenadas: ");
        frutas.ForEach(f => Console.Write($"{f} "));
        Console.WriteLine();

        Console.WriteLine($"Total frutas: {frutas.Count}");

        // ==========================================
        // 2. LIST con objetos
        // ==========================================
        Console.WriteLine("\n=== LIST CON OBJETOS ===\n");

        List<Alumno> alumnos = new List<Alumno>
        {
            new Alumno("Ana", 9.5),
            new Alumno("Luis", 7.2),
            new Alumno("Marta", 8.8),
            new Alumno("Pedro", 6.1)
        };

        // Ordenar por nota (descendente)
        alumnos.Sort((a, b) => b.Nota.CompareTo(a.Nota));

        Console.WriteLine("Ranking de alumnos:");
        for (int i = 0; i < alumnos.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {alumnos[i].Nombre} - {alumnos[i].Nota}");
        }

        // Buscar con Find / FindAll
        Alumno? mejor = alumnos.Find(a => a.Nota >= 9);
        Console.WriteLine($"\nMejor alumno: {mejor?.Nombre}");

        List<Alumno> aprobados = alumnos.FindAll(a => a.Nota >= 5);
        Console.WriteLine($"Aprobados: {aprobados.Count}");

        // ==========================================
        // 3. DICTIONARY<K, V> - Clave/Valor
        // ==========================================
        Console.WriteLine("\n=== DICTIONARY<K,V> ===\n");

        Dictionary<string, int> edades = new Dictionary<string, int>
        {
            { "Javi", 30 },
            { "Carlos", 25 },
            { "María", 28 }
        };

        // Añadir
        edades["Lucía"] = 22;
        edades.Add("Pedro", 35);

        // Acceder
        Console.WriteLine($"Edad de Javi: {edades["Javi"]}");

        // Acceso seguro con TryGetValue
        if (edades.TryGetValue("Carlos", out int edadCarlos))
        {
            Console.WriteLine($"Edad de Carlos: {edadCarlos}");
        }

        // Comprobar si existe una clave
        Console.WriteLine($"¿Existe 'Ana'? {edades.ContainsKey("Ana")}");
        Console.WriteLine($"¿Existe edad 28? {edades.ContainsValue(28)}");

        // Recorrer
        Console.WriteLine("\nTodas las personas:");
        foreach (KeyValuePair<string, int> par in edades)
        {
            Console.WriteLine($"  {par.Key}: {par.Value} años");
        }

        // Eliminar
        edades.Remove("Pedro");
        Console.WriteLine($"\nTotal personas: {edades.Count}");

        // ==========================================
        // 4. QUEUE<T> - Cola (FIFO: primero en entrar, primero en salir)
        // ==========================================
        Console.WriteLine("\n=== QUEUE (COLA) ===\n");

        Queue<string> cola = new Queue<string>();
        cola.Enqueue("Cliente 1");
        cola.Enqueue("Cliente 2");
        cola.Enqueue("Cliente 3");

        Console.WriteLine($"Siguiente: {cola.Peek()}");        // Ver sin sacar
        Console.WriteLine($"Atendido: {cola.Dequeue()}");      // Sacar
        Console.WriteLine($"Ahora siguiente: {cola.Peek()}");
        Console.WriteLine($"En cola: {cola.Count}");

        // ==========================================
        // 5. STACK<T> - Pila (LIFO: último en entrar, primero en salir)
        // ==========================================
        Console.WriteLine("\n=== STACK (PILA) ===\n");

        Stack<string> historial = new Stack<string>();
        historial.Push("google.com");
        historial.Push("youtube.com");
        historial.Push("github.com");

        Console.WriteLine($"Página actual: {historial.Peek()}");
        Console.WriteLine($"Atrás: {historial.Pop()}");
        Console.WriteLine($"Ahora en: {historial.Peek()}");
        Console.WriteLine($"Páginas en historial: {historial.Count}");
    }
}

// Clase auxiliar para el ejemplo
class Alumno
{
    public string Nombre { get; set; }
    public double Nota { get; set; }

    public Alumno(string nombre, double nota)
    {
        Nombre = nombre;
        Nota = nota;
    }
}
