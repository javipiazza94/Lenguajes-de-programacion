/// =============================================================
/// LECCIÓN: ENUMS EN C#
/// Conceptos: Declaración, valores, conversiones, Flags, switch
/// =============================================================

// ---------- ENUM BÁSICO ----------
enum DiaSemana
{
    Lunes,       // 0 por defecto
    Martes,      // 1
    Miercoles,   // 2
    Jueves,      // 3
    Viernes,     // 4
    Sabado,      // 5
    Domingo      // 6
}

// ---------- ENUM CON VALORES PERSONALIZADOS ----------
enum HttpStatus
{
    OK = 200,
    NotFound = 404,
    BadRequest = 400,
    Unauthorized = 401,
    InternalServerError = 500
}

// ---------- ENUM CON FLAGS (combinar valores) ----------
[Flags]
enum Permisos
{
    Ninguno = 0,
    Leer = 1,
    Escribir = 2,
    Ejecutar = 4,
    Todos = Leer | Escribir | Ejecutar  // 7
}

class Enums
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. USO BÁSICO
        // ==========================================
        Console.WriteLine("=== ENUM BÁSICO ===\n");

        DiaSemana hoy = DiaSemana.Miercoles;
        Console.WriteLine($"Hoy es: {hoy}");            // Miercoles
        Console.WriteLine($"Valor numérico: {(int)hoy}"); // 2

        // ==========================================
        // 2. ENUM EN SWITCH
        // ==========================================
        Console.WriteLine("\n=== SWITCH CON ENUM ===\n");

        switch (hoy)
        {
            case DiaSemana.Lunes:
            case DiaSemana.Martes:
            case DiaSemana.Miercoles:
            case DiaSemana.Jueves:
            case DiaSemana.Viernes:
                Console.WriteLine("Es día laborable 💼");
                break;
            case DiaSemana.Sabado:
            case DiaSemana.Domingo:
                Console.WriteLine("¡Es fin de semana! 🎉");
                break;
        }

        // ==========================================
        // 3. CONVERSIONES
        // ==========================================
        Console.WriteLine("\n=== CONVERSIONES ===\n");

        // Enum → int
        int valorNumerico = (int)DiaSemana.Viernes;
        Console.WriteLine($"Viernes = {valorNumerico}");

        // int → Enum
        DiaSemana dia = (DiaSemana)4;
        Console.WriteLine($"Día 4 = {dia}");

        // String → Enum
        DiaSemana diaDesdeTexto = Enum.Parse<DiaSemana>("Jueves");
        Console.WriteLine($"Desde texto: {diaDesdeTexto}");

        // String → Enum (seguro con TryParse)
        if (Enum.TryParse<DiaSemana>("Sabado", out DiaSemana resultado))
        {
            Console.WriteLine($"Parseado correctamente: {resultado}");
        }

        // Enum → String
        string nombreDia = DiaSemana.Lunes.ToString();
        Console.WriteLine($"Nombre: {nombreDia}");

        // ==========================================
        // 4. ITERAR SOBRE UN ENUM
        // ==========================================
        Console.WriteLine("\n=== ITERAR ENUM ===\n");

        foreach (DiaSemana d in Enum.GetValues<DiaSemana>())
        {
            Console.WriteLine($"  {(int)d} - {d}");
        }

        // ==========================================
        // 5. HTTP STATUS (valores personalizados)
        // ==========================================
        Console.WriteLine("\n=== ENUM CON VALORES CUSTOM ===\n");

        HttpStatus status = HttpStatus.NotFound;
        Console.WriteLine($"Status: {status} ({(int)status})");

        MostrarRespuesta(HttpStatus.OK);
        MostrarRespuesta(HttpStatus.InternalServerError);

        // ==========================================
        // 6. FLAGS (combinar valores)
        // ==========================================
        Console.WriteLine("\n=== FLAGS ===\n");

        Permisos usuario = Permisos.Leer | Permisos.Escribir;
        Console.WriteLine($"Permisos del usuario: {usuario}");  // Leer, Escribir

        // Comprobar si tiene un permiso
        bool puedeEjecutar = usuario.HasFlag(Permisos.Ejecutar);
        Console.WriteLine($"¿Puede ejecutar? {puedeEjecutar}");  // False

        bool puedeLeer = usuario.HasFlag(Permisos.Leer);
        Console.WriteLine($"¿Puede leer? {puedeLeer}");          // True

        // Añadir permiso
        usuario |= Permisos.Ejecutar;
        Console.WriteLine($"Tras añadir ejecutar: {usuario}");   // Todos

        // Quitar permiso
        usuario &= ~Permisos.Escribir;
        Console.WriteLine($"Tras quitar escribir: {usuario}");   // Leer, Ejecutar
    }

    static void MostrarRespuesta(HttpStatus status)
    {
        string emoji = status switch
        {
            HttpStatus.OK => "✅",
            HttpStatus.NotFound => "🔍",
            HttpStatus.Unauthorized => "🔒",
            HttpStatus.InternalServerError => "💥",
            _ => "❓"
        };
        Console.WriteLine($"  {emoji} {(int)status} {status}");
    }
}
