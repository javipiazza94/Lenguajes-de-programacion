/// =============================================================
/// LECCIÓN: CONDICIONALES EN C#
/// Conceptos: if, else, else if, operadores, ternario, null checks
/// =============================================================

class Condicionales
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. IF-ELSE BÁSICO
        // ==========================================
        Console.WriteLine("=== IF-ELSE BÁSICO ===\n");

        Console.WriteLine("Introduce tu edad:");
        int edad = int.Parse(Console.ReadLine() ?? "0");

        if (edad >= 18)
        {
            Console.WriteLine("Eres mayor de edad ✅");
        }
        else
        {
            Console.WriteLine("Eres menor de edad ❌");
        }

        // ==========================================
        // 2. ELSE IF (múltiples condiciones)
        // ==========================================
        Console.WriteLine("\n=== ELSE IF ===\n");

        Console.WriteLine("Introduce tu nota (0-10):");
        double nota = double.Parse(Console.ReadLine() ?? "0");

        if (nota >= 9)
        {
            Console.WriteLine("Sobresaliente 🏆");
        }
        else if (nota >= 7)
        {
            Console.WriteLine("Notable 👍");
        }
        else if (nota >= 5)
        {
            Console.WriteLine("Aprobado ✅");
        }
        else
        {
            Console.WriteLine("Suspenso ❌");
        }

        // ==========================================
        // 3. OPERADORES LÓGICOS
        // ==========================================
        Console.WriteLine("\n=== OPERADORES LÓGICOS ===\n");

        Console.WriteLine("¿Tienes carnet? (si/no):");
        string carnet = Console.ReadLine() ?? "no";
        bool tieneCarnet = carnet.Equals("si", StringComparison.OrdinalIgnoreCase);

        // AND (&&) — ambas condiciones deben ser true
        if (edad >= 18 && tieneCarnet)
        {
            Console.WriteLine("Puedes conducir 🚗");
        }

        // OR (||) — al menos una condición debe ser true
        if (edad < 16 || !tieneCarnet)
        {
            Console.WriteLine("No puedes conducir solo");
        }

        // NOT (!) — niega la condición
        if (!tieneCarnet)
        {
            Console.WriteLine("Necesitas sacarte el carnet primero");
        }

        // ==========================================
        // 4. OPERADORES DE COMPARACIÓN
        // ==========================================
        Console.WriteLine("\n=== OPERADORES DE COMPARACIÓN ===\n");

        int a = 10, b = 20;

        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"a == b → {a == b}");     // Igual
        Console.WriteLine($"a != b → {a != b}");     // Distinto
        Console.WriteLine($"a > b  → {a > b}");      // Mayor
        Console.WriteLine($"a < b  → {a < b}");      // Menor
        Console.WriteLine($"a >= b → {a >= b}");     // Mayor o igual
        Console.WriteLine($"a <= b → {a <= b}");     // Menor o igual

        // ==========================================
        // 5. OPERADOR TERNARIO (if en una línea)
        // ==========================================
        Console.WriteLine("\n=== OPERADOR TERNARIO ===\n");

        // condición ? valorSiTrue : valorSiFalse
        string resultado = (edad >= 18) ? "Mayor de edad" : "Menor de edad";
        Console.WriteLine(resultado);

        // Ternario anidado (no abusar, pierde legibilidad)
        string categoria = (edad < 13) ? "Niño"
                         : (edad < 18) ? "Adolescente"
                         : (edad < 65) ? "Adulto"
                         : "Jubilado";
        Console.WriteLine($"Categoría: {categoria}");

        // ==========================================
        // 6. COMPARAR STRINGS
        // ==========================================
        Console.WriteLine("\n=== COMPARAR STRINGS ===\n");

        string nombre1 = "Juan";
        string nombre2 = "juan";

        // == compara exacto (case-sensitive)
        Console.WriteLine($"'Juan' == 'juan': {nombre1 == nombre2}");  // False

        // Equals con StringComparison (ignorar mayúsculas)
        Console.WriteLine($"Equals ignore case: {nombre1.Equals(nombre2, StringComparison.OrdinalIgnoreCase)}");  // True

        // string.Compare → devuelve 0 si iguales
        int comp = string.Compare(nombre1, nombre2, ignoreCase: true);
        Console.WriteLine($"Compare (0=iguales): {comp}");

        // IsNullOrEmpty / IsNullOrWhiteSpace
        string? vacia = "";
        string? espacios = "   ";
        Console.WriteLine($"¿Vacía? {string.IsNullOrEmpty(vacia)}");           // True
        Console.WriteLine($"¿Solo espacios? {string.IsNullOrWhiteSpace(espacios)}"); // True

        // ==========================================
        // 7. NULL CHECKS (comprobaciones de nulo)
        // ==========================================
        Console.WriteLine("\n=== NULL CHECKS ===\n");

        string? texto = null;

        // Forma clásica
        if (texto != null)
        {
            Console.WriteLine(texto.Length);
        }

        // Operador ?? (null coalescing) → valor por defecto si es null
        string seguro = texto ?? "Valor por defecto";
        Console.WriteLine($"Con ??: {seguro}");

        // Operador ?. (null conditional) → no lanza error si es null
        int? longitud = texto?.Length;  // null en vez de NullReferenceException
        Console.WriteLine($"Con ?.: {longitud}");

        // ??= asignar solo si es null
        texto ??= "Asignado porque era null";
        Console.WriteLine($"Con ??=: {texto}");

        // ==========================================
        // 8. IF CON PATTERN MATCHING (C# moderno)
        // ==========================================
        Console.WriteLine("\n=== PATTERN MATCHING ===\n");

        object valor = 42;

        // is + tipo → comprueba y castea en una línea
        if (valor is int numero)
        {
            Console.WriteLine($"Es un int: {numero}");
        }

        // is + rango
        if (edad is >= 18 and <= 65)
        {
            Console.WriteLine("Edad laboral");
        }

        if (edad is < 18 or > 65)
        {
            Console.WriteLine("Fuera de edad laboral");
        }

        // not
        if (carnet is not "si")
        {
            Console.WriteLine("No tiene carnet (pattern matching)");
        }
    }
}
