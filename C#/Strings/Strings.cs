/// =============================================================
/// LECCIÓN: STRINGS EN C#
/// Conceptos: Métodos, interpolación, StringBuilder, formato
/// =============================================================

class Strings
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. DECLARACIÓN E INTERPOLACIÓN
        // ==========================================
        Console.WriteLine("=== DECLARACIÓN ===\n");

        string nombre = "Javier";
        string apellido = "Puente";

        // Concatenación clásica
        string completo1 = nombre + " " + apellido;

        // Interpolación (preferido)
        string completo2 = $"{nombre} {apellido}";

        // String.Format
        string completo3 = string.Format("{0} {1}", nombre, apellido);

        Console.WriteLine(completo2);

        // Cadena multilínea con @
        string ruta = @"C:\Users\Javi\Documentos\archivo.txt";
        Console.WriteLine($"Ruta: {ruta}");

        // ==========================================
        // 2. PROPIEDADES BÁSICAS
        // ==========================================
        Console.WriteLine("\n=== PROPIEDADES ===\n");

        string texto = "Hola Mundo";
        Console.WriteLine($"Texto: '{texto}'");
        Console.WriteLine($"Longitud: {texto.Length}");
        Console.WriteLine($"Primer carácter: {texto[0]}");
        Console.WriteLine($"Último carácter: {texto[^1]}");
        Console.WriteLine($"¿Está vacío? {string.IsNullOrEmpty(texto)}");
        Console.WriteLine($"¿Vacío o espacios? {string.IsNullOrWhiteSpace("   ")}");

        // ==========================================
        // 3. MÉTODOS DE BÚSQUEDA
        // ==========================================
        Console.WriteLine("\n=== BÚSQUEDA ===\n");

        string frase = "El gato negro y el gato blanco";

        Console.WriteLine($"¿Contiene 'gato'? {frase.Contains("gato")}");
        Console.WriteLine($"¿Empieza con 'El'? {frase.StartsWith("El")}");
        Console.WriteLine($"¿Termina con 'blanco'? {frase.EndsWith("blanco")}");
        Console.WriteLine($"Posición de 'negro': {frase.IndexOf("negro")}");
        Console.WriteLine($"Última posición de 'gato': {frase.LastIndexOf("gato")}");

        // ==========================================
        // 4. MÉTODOS DE TRANSFORMACIÓN
        // ==========================================
        Console.WriteLine("\n=== TRANSFORMACIÓN ===\n");

        string original = "  Hola Mundo  ";
        Console.WriteLine($"Trim: '{original.Trim()}'");
        Console.WriteLine($"TrimStart: '{original.TrimStart()}'");
        Console.WriteLine($"TrimEnd: '{original.TrimEnd()}'");
        Console.WriteLine($"Mayúsculas: {original.Trim().ToUpper()}");
        Console.WriteLine($"Minúsculas: {original.Trim().ToLower()}");
        Console.WriteLine($"Reemplazar: {original.Trim().Replace("Mundo", "C#")}");
        Console.WriteLine($"Substring(0,4): {original.Trim().Substring(0, 4)}");

        // ==========================================
        // 5. SPLIT Y JOIN
        // ==========================================
        Console.WriteLine("\n=== SPLIT / JOIN ===\n");

        string csv = "Manzana,Plátano,Naranja,Kiwi";
        string[] frutas = csv.Split(',');

        Console.WriteLine("Frutas separadas:");
        foreach (string fruta in frutas)
        {
            Console.WriteLine($"  - {fruta}");
        }

        // Unir de nuevo
        string unidas = string.Join(" | ", frutas);
        Console.WriteLine($"\nUnidas: {unidas}");

        // Split por múltiples separadores
        string datos = "uno;dos,tres|cuatro";
        string[] partes = datos.Split(new[] { ';', ',', '|' });
        Console.WriteLine($"Separados: {string.Join(", ", partes)}");

        // ==========================================
        // 6. COMPARACIONES
        // ==========================================
        Console.WriteLine("\n=== COMPARACIONES ===\n");

        string a = "hola";
        string b = "HOLA";

        Console.WriteLine($"== : {a == b}");                                       // False
        Console.WriteLine($"Equals: {a.Equals(b)}");                               // False
        Console.WriteLine($"IgnoreCase: {a.Equals(b, StringComparison.OrdinalIgnoreCase)}"); // True
        Console.WriteLine($"Compare: {string.Compare(a, b, true)}");                // 0 (iguales)

        // ==========================================
        // 7. STRINGBUILDER (para muchas concatenaciones)
        // ==========================================
        Console.WriteLine("\n=== STRINGBUILDER ===\n");

        // string es INMUTABLE: cada + crea un nuevo objeto
        // StringBuilder es MUTABLE: modifica el mismo objeto (más eficiente)

        var sb = new System.Text.StringBuilder();
        sb.Append("Hola");
        sb.Append(" ");
        sb.Append("Mundo");
        sb.AppendLine("!");        // Añade + salto de línea
        sb.AppendLine("Segunda línea");
        sb.Insert(0, ">>> ");      // Insertar al inicio
        sb.Replace("Mundo", "C#"); // Reemplazar

        Console.WriteLine(sb.ToString());
        Console.WriteLine($"Longitud del StringBuilder: {sb.Length}");

        // ==========================================
        // 8. FORMATO DE NÚMEROS Y FECHAS
        // ==========================================
        Console.WriteLine("=== FORMATO ===\n");

        double precio = 1234.5678;
        Console.WriteLine($"Normal: {precio}");
        Console.WriteLine($"2 decimales: {precio:F2}");        // 1234.57
        Console.WriteLine($"Moneda: {precio:C}");              // 1.234,57 €
        Console.WriteLine($"Separador miles: {precio:N2}");    // 1.234,57
        Console.WriteLine($"Porcentaje: {0.856:P1}");          // 85,6%

        DateTime ahora = DateTime.Now;
        Console.WriteLine($"\nFecha: {ahora:dd/MM/yyyy}");
        Console.WriteLine($"Hora: {ahora:HH:mm:ss}");
        Console.WriteLine($"Completa: {ahora:dd/MM/yyyy HH:mm}");

        // ==========================================
        // 9. CHAR (caracteres individuales)
        // ==========================================
        Console.WriteLine("\n=== CHAR ===\n");

        char letra = 'A';
        Console.WriteLine($"¿Es letra? {char.IsLetter(letra)}");
        Console.WriteLine($"¿Es dígito? {char.IsDigit('5')}");
        Console.WriteLine($"¿Es mayúscula? {char.IsUpper(letra)}");
        Console.WriteLine($"A minúscula: {char.ToLower(letra)}");
        Console.WriteLine($"¿Es espacio? {char.IsWhiteSpace(' ')}");
    }
}
