/// =============================================================
/// LECCIÓN: BUCLE WHILE EN C#
/// Conceptos: while, do-while, break, continue, bucles infinitos
/// =============================================================

class While
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. WHILE BÁSICO
        // ==========================================
        Console.WriteLine("=== WHILE BÁSICO ===\n");

        // Imprime del 1 al 5
        int i = 1;
        while (i <= 5)
        {
            Console.Write($"{i} ");
            i++;
        }
        Console.WriteLine();

        // Cuenta atrás
        int cuenta = 5;
        while (cuenta > 0)
        {
            Console.Write($"{cuenta}... ");
            cuenta--;
        }
        Console.WriteLine("¡Despegue! 🚀");

        // ==========================================
        // 2. JUEGO: ADIVINAR NÚMERO
        // ==========================================
        Console.WriteLine("\n=== JUEGO: ADIVINAR NÚMERO ===\n");

        Random random = new Random();
        int secreto = random.Next(1, 21);      // Número aleatorio del 1 al 20
        int intento = 0;
        int intentos = 0;

        Console.WriteLine("He pensado un número del 1 al 20. ¡Adivínalo!");

        while (intento != secreto)
        {
            Console.Write("Tu número: ");
            intento = int.Parse(Console.ReadLine() ?? "0");
            intentos++;

            if (intento > secreto)
            {
                Console.WriteLine("⬇️ Demasiado alto");
            }
            else if (intento < secreto)
            {
                Console.WriteLine("⬆️ Demasiado bajo");
            }
        }

        Console.WriteLine($"🎉 ¡Correcto! Lo adivinaste en {intentos} intentos");

        // ==========================================
        // 3. DO-WHILE (ejecuta al menos UNA vez)
        // ==========================================
        Console.WriteLine("\n=== DO-WHILE ===\n");

        // Diferencia con while: la condición se comprueba DESPUÉS
        // Se garantiza que el bloque se ejecuta mínimo 1 vez

        string respuesta;
        do
        {
            Console.Write("Escribe 'salir' para terminar: ");
            respuesta = Console.ReadLine() ?? "";

            if (respuesta != "salir")
            {
                Console.WriteLine($"Has escrito: '{respuesta}'");
            }
        } while (respuesta != "salir");

        Console.WriteLine("¡Saliste del bucle!");

        // ==========================================
        // 4. MENÚ INTERACTIVO (caso de uso real)
        // ==========================================
        Console.WriteLine("\n=== MENÚ INTERACTIVO ===\n");

        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("--- MENÚ ---");
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Mostrar fecha");
            Console.WriteLine("3. Número aleatorio");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine() ?? "0";

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("¡Hola! 👋\n");
                    break;
                case "2":
                    Console.WriteLine($"Hoy es {DateTime.Now:dd/MM/yyyy}\n");
                    break;
                case "3":
                    Console.WriteLine($"Número: {random.Next(1, 100)}\n");
                    break;
                case "0":
                    salir = true;
                    Console.WriteLine("Adiós 👋\n");
                    break;
                default:
                    Console.WriteLine("Opción no válida ❌\n");
                    break;
            }
        }

        // ==========================================
        // 5. BREAK Y CONTINUE
        // ==========================================
        Console.WriteLine("=== BREAK Y CONTINUE ===\n");

        // BREAK: sale del bucle completamente
        Console.Write("Break (para al llegar a 5): ");
        int j = 0;
        while (true)  // Bucle "infinito"
        {
            if (j == 5) break;   // Sale del while
            Console.Write($"{j} ");
            j++;
        }
        Console.WriteLine();

        // CONTINUE: salta a la siguiente iteración
        Console.Write("Continue (salta los pares): ");
        int k = 0;
        while (k < 10)
        {
            k++;
            if (k % 2 == 0) continue;   // Salta al siguiente ciclo
            Console.Write($"{k} ");
        }
        Console.WriteLine();

        // ==========================================
        // 6. WHILE CON VALIDACIÓN DE INPUT
        // ==========================================
        Console.WriteLine("\n=== VALIDACIÓN DE INPUT ===\n");

        int numero = -1;
        while (numero < 1 || numero > 100)
        {
            Console.Write("Introduce un número del 1 al 100: ");
            if (!int.TryParse(Console.ReadLine(), out numero) || numero < 1 || numero > 100)
            {
                Console.WriteLine("❌ Número no válido, inténtalo de nuevo");
                numero = -1;  // Reset para que el while siga
            }
        }
        Console.WriteLine($"✅ Número válido: {numero}");

        // ==========================================
        // 7. TABLA DE MULTIPLICAR
        // ==========================================
        Console.WriteLine("\n=== TABLA DE MULTIPLICAR ===\n");

        Console.Write("¿De qué número quieres la tabla? ");
        int tabla = int.Parse(Console.ReadLine() ?? "1");
        int fila = 1;

        while (fila <= 10)
        {
            Console.WriteLine($"  {tabla} × {fila} = {tabla * fila}");
            fila++;
        }
    }
}
