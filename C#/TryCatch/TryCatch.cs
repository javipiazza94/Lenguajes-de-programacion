/// =============================================================
/// LECCIÓN: TRY-CATCH EN C#
/// Conceptos: try, catch, finally, throw, excepciones personalizadas
/// =============================================================

class TryCatch
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. TRY-CATCH BÁSICO
        // ==========================================
        Console.WriteLine("=== TRY-CATCH BÁSICO ===\n");

        try
        {
            Console.Write("Introduce un número: ");
            int numero = int.Parse(Console.ReadLine() ?? "0");
            int resultado = 100 / numero;
            Console.WriteLine($"100 / {numero} = {resultado}");
        }
        catch (FormatException)
        {
            Console.WriteLine("❌ Error: Eso no es un número válido");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("❌ Error: No se puede dividir por cero");
        }
        catch (Exception ex)
        {
            // Catch genérico (captura todo lo demás)
            Console.WriteLine($"❌ Error inesperado: {ex.Message}");
        }
        finally
        {
            // SIEMPRE se ejecuta (haya error o no)
            Console.WriteLine("✅ Bloque finally ejecutado\n");
        }

        // ==========================================
        // 2. MÚLTIPLES CATCH CON INFORMACIÓN
        // ==========================================
        Console.WriteLine("=== INFORMACIÓN DEL ERROR ===\n");

        try
        {
            int[] numeros = { 1, 2, 3 };
            Console.WriteLine(numeros[10]); // IndexOutOfRangeException
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"Tipo: {ex.GetType().Name}");
            Console.WriteLine($"Mensaje: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}\n");
        }

        // ==========================================
        // 3. THROW (LANZAR EXCEPCIONES)
        // ==========================================
        Console.WriteLine("=== THROW ===\n");

        try
        {
            ValidarEdad(15);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error de validación: {ex.Message}");
        }

        try
        {
            ValidarEdad(25);
            Console.WriteLine("Edad validada correctamente ✅");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // ==========================================
        // 4. EXCEPCIÓN PERSONALIZADA
        // ==========================================
        Console.WriteLine("\n=== EXCEPCIÓN PERSONALIZADA ===\n");

        try
        {
            RetirarDinero(1000, 1500);
        }
        catch (SaldoInsuficienteException ex)
        {
            Console.WriteLine($"❌ {ex.Message}");
            Console.WriteLine($"   Saldo: {ex.SaldoActual}€, Intentó retirar: {ex.CantidadSolicitada}€");
        }

        // ==========================================
        // 5. TRY-CATCH CON WHEN (FILTROS)
        // ==========================================
        Console.WriteLine("\n=== CATCH CON FILTRO (WHEN) ===\n");

        try
        {
            int[] datos = { };
            Console.WriteLine(datos[0]);
        }
        catch (Exception ex) when (ex is IndexOutOfRangeException)
        {
            Console.WriteLine("El array está vacío");
        }
        catch (Exception ex) when (ex.Message.Contains("OutOfRange"))
        {
            Console.WriteLine("Error de rango detectado por filtro");
        }

        // ==========================================
        // 6. PATRÓN TRY-PARSE (EVITAR EXCEPCIONES)
        // ==========================================
        Console.WriteLine("\n=== TRYPARSE (SIN EXCEPCIONES) ===\n");

        string input = "abc";

        // MAL: Usar try-catch para control de flujo
        // BIEN: Usar TryParse
        if (int.TryParse(input, out int valor))
        {
            Console.WriteLine($"Número válido: {valor}");
        }
        else
        {
            Console.WriteLine($"'{input}' no es un número válido (sin excepción)");
        }
    }

    // Método que lanza excepción
    static void ValidarEdad(int edad)
    {
        if (edad < 18)
        {
            throw new ArgumentException($"La edad debe ser >= 18. Recibido: {edad}");
        }
    }

    // Método que lanza excepción personalizada
    static void RetirarDinero(decimal saldo, decimal cantidad)
    {
        if (cantidad > saldo)
        {
            throw new SaldoInsuficienteException(saldo, cantidad);
        }
        Console.WriteLine($"Retiro de {cantidad}€ exitoso");
    }
}

// ---------- EXCEPCIÓN PERSONALIZADA ----------
class SaldoInsuficienteException : Exception
{
    public decimal SaldoActual { get; }
    public decimal CantidadSolicitada { get; }

    public SaldoInsuficienteException(decimal saldo, decimal cantidad)
        : base($"Saldo insuficiente para retirar {cantidad}€")
    {
        SaldoActual = saldo;
        CantidadSolicitada = cantidad;
    }
}
