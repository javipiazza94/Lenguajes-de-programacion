/// =============================================================
/// LECCIÓN: SWITCH EN C#
/// Conceptos: switch clásico, when, pattern matching, expresión switch
/// =============================================================

class Switch
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. SWITCH CLÁSICO (con constantes)
        // ==========================================
        Console.WriteLine("=== SWITCH CLÁSICO ===\n");

        Console.WriteLine("Introduce un mes (1-12):");
        int mes = int.Parse(Console.ReadLine() ?? "1");

        switch (mes)
        {
            case 1:  Console.WriteLine("Enero");      break;
            case 2:  Console.WriteLine("Febrero");    break;
            case 3:  Console.WriteLine("Marzo");      break;
            case 4:  Console.WriteLine("Abril");      break;
            case 5:  Console.WriteLine("Mayo");       break;
            case 6:  Console.WriteLine("Junio");      break;
            case 7:  Console.WriteLine("Julio");      break;
            case 8:  Console.WriteLine("Agosto");     break;
            case 9:  Console.WriteLine("Septiembre"); break;
            case 10: Console.WriteLine("Octubre");    break;
            case 11: Console.WriteLine("Noviembre");  break;
            case 12: Console.WriteLine("Diciembre");  break;
            default: Console.WriteLine("¡ESE MES NO EXISTE!"); break;
        }

        // ==========================================
        // 2. SWITCH CON AGRUPACIÓN DE CASES
        // ==========================================
        Console.WriteLine("\n=== AGRUPACIÓN DE CASES ===\n");

        string estacion = mes switch
        {
            // No hace falta repetir la lógica
            _ => ""
        };

        switch (mes)
        {
            case 12: case 1: case 2:
                Console.WriteLine("❄️ Invierno");
                break;
            case 3: case 4: case 5:
                Console.WriteLine("🌸 Primavera");
                break;
            case 6: case 7: case 8:
                Console.WriteLine("☀️ Verano");
                break;
            case 9: case 10: case 11:
                Console.WriteLine("🍂 Otoño");
                break;
        }

        // ==========================================
        // 3. SWITCH CON WHEN (filtros)
        // ==========================================
        Console.WriteLine("\n=== SWITCH CON WHEN ===\n");

        Console.WriteLine("Introduce tu edad:");
        int edad = int.Parse(Console.ReadLine() ?? "0");

        switch (edad)
        {
            case int n when n < 0:
                Console.WriteLine("❌ La edad no puede ser negativa");
                break;
            case int n when n < 3:
                Console.WriteLine("👶 Bebé");
                break;
            case int n when n < 13:
                Console.WriteLine("🧒 Niño");
                break;
            case int n when n < 18:
                Console.WriteLine("🧑 Adolescente");
                break;
            case int n when n < 30:
                Console.WriteLine("👤 Joven");
                break;
            case int n when n < 65:
                Console.WriteLine("🧑‍💼 Adulto");
                break;
            case int n when n >= 65:
                Console.WriteLine("👴 Jubilado");
                break;
        }

        // ==========================================
        // 4. SWITCH CON STRINGS
        // ==========================================
        Console.WriteLine("\n=== SWITCH CON STRINGS ===\n");

        Console.WriteLine("Introduce un color (rojo/verde/azul):");
        string color = (Console.ReadLine() ?? "").ToLower();

        switch (color)
        {
            case "rojo":
                Console.WriteLine("🔴 Has elegido rojo");
                break;
            case "verde":
                Console.WriteLine("🟢 Has elegido verde");
                break;
            case "azul":
                Console.WriteLine("🔵 Has elegido azul");
                break;
            case "":
                Console.WriteLine("No has escrito nada");
                break;
            default:
                Console.WriteLine($"'{color}' no es un color válido");
                break;
        }

        // ==========================================
        // 5. SWITCH EXPRESSION (C# 8+, moderno)
        // ==========================================
        Console.WriteLine("\n=== SWITCH EXPRESSION ===\n");

        // En vez de 'switch(variable) { case: ... }' usamos '=>'
        // Más compacto y devuelve un valor directamente

        string categoria = edad switch
        {
            < 0   => "Inválido",
            < 13  => "Niño",
            < 18  => "Adolescente",
            < 65  => "Adulto",
            _     => "Jubilado"      // _ es el default
        };
        Console.WriteLine($"Categoría: {categoria}");

        // Con strings
        string emoji = color switch
        {
            "rojo"  => "🔴",
            "verde" => "🟢",
            "azul"  => "🔵",
            _       => "❓"
        };
        Console.WriteLine($"Emoji: {emoji}");

        // ==========================================
        // 6. SWITCH CON TIPOS (type pattern)
        // ==========================================
        Console.WriteLine("\n=== SWITCH CON TIPOS ===\n");

        // Muy útil para polimorfismo y APIs con tipos mixtos
        object[] datos = { 42, "Hola", 3.14, true, null!, 'A' };

        foreach (object dato in datos)
        {
            string tipo = dato switch
            {
                int i    => $"Entero: {i}",
                string s => $"String: \"{s}\" (longitud {s.Length})",
                double d => $"Double: {d}",
                bool b   => $"Boolean: {b}",
                char c   => $"Char: '{c}'",
                null     => "Es null",
                _        => $"Tipo desconocido: {dato.GetType().Name}"
            };
            Console.WriteLine($"  {tipo}");
        }

        // ==========================================
        // 7. SWITCH CON TUPLAS
        // ==========================================
        Console.WriteLine("\n=== SWITCH CON TUPLAS ===\n");

        // Piedra, Papel o Tijera
        string jugador = "piedra";
        string maquina = "tijera";

        string resultado = (jugador, maquina) switch
        {
            ("piedra", "tijera")  => "¡Ganaste! 🎉",
            ("tijera", "papel")   => "¡Ganaste! 🎉",
            ("papel", "piedra")   => "¡Ganaste! 🎉",
            var (j, m) when j == m => "Empate 🤝",
            _                      => "Perdiste 😞"
        };
        Console.WriteLine($"{jugador} vs {maquina}: {resultado}");
    }
}
