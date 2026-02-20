/// =============================================================
/// LECCIÓN: BUCLE FOR EN C#
/// Conceptos: for, foreach, for anidado, clases anónimas, Range
/// =============================================================

class For
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. FOR BÁSICO
        // ==========================================
        Console.WriteLine("=== FOR BÁSICO ===\n");

        // for (inicialización; condición; incremento)
        Console.Write("Del 1 al 10: ");
        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        // Cuenta atrás
        Console.Write("Cuenta atrás: ");
        for (int i = 5; i >= 1; i--)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine("¡Boom! 💥");

        // De 2 en 2
        Console.Write("Pares: ");
        for (int i = 0; i <= 20; i += 2)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        // ==========================================
        // 2. FOREACH (recorrer colecciones)
        // ==========================================
        Console.WriteLine("\n=== FOREACH ===\n");

        string[] frutas = { "🍎 Manzana", "🍌 Plátano", "🍊 Naranja", "🥝 Kiwi" };

        foreach (string fruta in frutas)
        {
            Console.WriteLine($"  Fruta: {fruta}");
        }

        // foreach con índice (usando Select de LINQ)
        Console.WriteLine("\nCon índice:");
        foreach (var (fruta, indice) in frutas.Select((f, i) => (f, i)))
        {
            Console.WriteLine($"  [{indice}] {fruta}");
        }

        // ==========================================
        // 3. FOR VS FOREACH
        // ==========================================
        Console.WriteLine("\n=== FOR VS FOREACH ===\n");

        int[] numeros = { 10, 20, 30, 40, 50 };

        // FOR: cuando necesitas el índice o modificar el array
        Console.Write("For (×2): ");
        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] *= 2;  // Podemos modificar el array
            Console.Write($"{numeros[i]} ");
        }
        Console.WriteLine();

        // FOREACH: cuando solo lees (más limpio)
        // foreach es de SOLO LECTURA, no puedes modificar el elemento
        Console.Write("Foreach: ");
        foreach (int n in numeros)
        {
            Console.Write($"{n} ");
        }
        Console.WriteLine();

        // ==========================================
        // 4. FOR ANIDADO (matrices/tablas)
        // ==========================================
        Console.WriteLine("\n=== FOR ANIDADO ===\n");

        // Tabla de multiplicar del 1 al 5
        Console.WriteLine("Tabla de multiplicar (1-5):");
        for (int fila = 1; fila <= 5; fila++)
        {
            for (int col = 1; col <= 5; col++)
            {
                Console.Write($"{fila * col,4}");  // ,4 = padding de 4 espacios
            }
            Console.WriteLine();
        }

        // Patrón de triángulo
        Console.WriteLine("\nTriángulo:");
        for (int fila = 1; fila <= 5; fila++)
        {
            for (int col = 0; col < fila; col++)
            {
                Console.Write("★ ");
            }
            Console.WriteLine();
        }

        // ==========================================
        // 5. VAR Y TIPOS IMPLÍCITOS
        // ==========================================
        Console.WriteLine("\n=== VAR (TIPO IMPLÍCITO) ===\n");

        // 'var' deja que el compilador infiera el tipo
        var entero = 42;              // int
        var texto = "Hola";           // string
        var decimal_ = 3.14;          // double
        var lista = new[] { 1, 2, 3 }; // int[]

        Console.WriteLine($"var entero → {entero.GetType().Name}: {entero}");
        Console.WriteLine($"var texto → {texto.GetType().Name}: {texto}");
        Console.WriteLine($"var decimal → {decimal_.GetType().Name}: {decimal_}");
        Console.WriteLine($"var lista → {lista.GetType().Name}: [{string.Join(", ", lista)}]");

        // var con arrays mixtos → se infiere el tipo común
        var datos = new[] { 23, 78, 97679.344, 986.98 }; // double[]
        Console.WriteLine($"var datos → {datos.GetType().Name}: [{string.Join(", ", datos)}]");

        // ==========================================
        // 6. CLASES ANÓNIMAS
        // ==========================================
        Console.WriteLine("\n=== CLASES ANÓNIMAS ===\n");

        // Crear objetos sin definir una clase
        var persona = new { Nombre = "Javi", Edad = 30, Ciudad = "Bilbao" };
        Console.WriteLine($"Persona: {persona.Nombre}, {persona.Edad} años, {persona.Ciudad}");

        // Array de clases anónimas
        var empleados = new[]
        {
            new { Nombre = "Ana", Puesto = "Developer", Salario = 35000 },
            new { Nombre = "Luis", Puesto = "Designer", Salario = 30000 },
            new { Nombre = "Marta", Puesto = "Manager", Salario = 45000 }
        };

        Console.WriteLine("\nEmpleados:");
        foreach (var emp in empleados)
        {
            Console.WriteLine($"  {emp.Nombre} - {emp.Puesto} - {emp.Salario}€");
        }

        // ==========================================
        // 7. BREAK Y CONTINUE EN FOR
        // ==========================================
        Console.WriteLine("\n=== BREAK Y CONTINUE ===\n");

        // Buscar un elemento (break al encontrarlo)
        int[] valores = { 4, 8, 15, 16, 23, 42 };
        int buscar = 16;

        Console.Write($"Buscando {buscar}: ");
        for (int i = 0; i < valores.Length; i++)
        {
            if (valores[i] == buscar)
            {
                Console.WriteLine($"Encontrado en posición {i} ✅");
                break;  // No sigue buscando
            }
        }

        // Saltar ciertos elementos (continue)
        Console.Write("Solo impares: ");
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 == 0) continue;  // Salta los pares
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        // ==========================================
        // 8. EJERCICIO: FizzBuzz
        // ==========================================
        Console.WriteLine("\n=== FIZZBUZZ ===\n");

        // Clásico ejercicio de programación:
        // - Múltiplo de 3 → "Fizz"
        // - Múltiplo de 5 → "Buzz"
        // - Múltiplo de ambos → "FizzBuzz"
        // - Si no, el número

        for (int n = 1; n <= 30; n++)
        {
            if (n % 15 == 0)
                Console.Write("FizzBuzz ");
            else if (n % 3 == 0)
                Console.Write("Fizz ");
            else if (n % 5 == 0)
                Console.Write("Buzz ");
            else
                Console.Write($"{n} ");
        }
        Console.WriteLine();
    }
}