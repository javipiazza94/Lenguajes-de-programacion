/// ==================================================================
/// LECCIÓN: LINQ EN C# (Language Integrated Query)
/// Conceptos: Where, Select, OrderBy, GroupBy, Aggregate, Join...
/// ==================================================================

class LINQLesson
{
    static void Main(string[] args)
    {
        // Datos de ejemplo
        List<int> numeros = new List<int> { 3, 7, 1, 9, 4, 6, 2, 8, 5, 10 };

        List<Producto> productos = new List<Producto>
        {
            new("Laptop", "Electrónica", 999.99),
            new("Ratón", "Electrónica", 29.99),
            new("Teclado", "Electrónica", 79.99),
            new("Camiseta", "Ropa", 19.99),
            new("Pantalón", "Ropa", 49.99),
            new("Chaqueta", "Ropa", 89.99),
            new("Pan", "Comida", 1.50),
            new("Leche", "Comida", 0.99),
            new("Manzanas", "Comida", 2.50)
        };

        // ==========================================
        // 1. WHERE (Filtrar)
        // ==========================================
        Console.WriteLine("=== WHERE (Filtrar) ===\n");

        // Sintaxis de método (lambda) — la más usada
        var pares = numeros.Where(n => n % 2 == 0);
        Console.WriteLine($"Pares: {string.Join(", ", pares)}");

        // Sintaxis de consulta (estilo SQL)
        var paresSQL = from n in numeros
                       where n % 2 == 0
                       select n;
        Console.WriteLine($"Pares (SQL): {string.Join(", ", paresSQL)}");

        // Filtrar productos caros
        var caros = productos.Where(p => p.Precio > 50);
        Console.WriteLine("\nProductos > 50€:");
        foreach (var p in caros)
            Console.WriteLine($"  {p.Nombre}: {p.Precio}€");

        // ==========================================
        // 2. SELECT (Proyectar / transformar)
        // ==========================================
        Console.WriteLine("\n=== SELECT (Proyectar) ===\n");

        var duplicados = numeros.Select(n => n * 2);
        Console.WriteLine($"Duplicados: {string.Join(", ", duplicados)}");

        // Proyectar a un tipo anónimo
        var resumen = productos.Select(p => new { p.Nombre, PrecioConIVA = p.Precio * 1.21 });
        Console.WriteLine("\nPrecios con IVA:");
        foreach (var r in resumen)
            Console.WriteLine($"  {r.Nombre}: {r.PrecioConIVA:F2}€");

        // Solo los nombres
        var nombres = productos.Select(p => p.Nombre);
        Console.WriteLine($"\nNombres: {string.Join(", ", nombres)}");

        // ==========================================
        // 3. ORDERBY (Ordenar)
        // ==========================================
        Console.WriteLine("\n=== ORDERBY (Ordenar) ===\n");

        var ordenados = numeros.OrderBy(n => n);
        Console.WriteLine($"Ascendente: {string.Join(", ", ordenados)}");

        var descendente = numeros.OrderByDescending(n => n);
        Console.WriteLine($"Descendente: {string.Join(", ", descendente)}");

        // Ordenar productos por precio
        var porPrecio = productos.OrderBy(p => p.Precio);
        Console.WriteLine("\nPor precio:");
        foreach (var p in porPrecio)
            Console.WriteLine($"  {p.Nombre}: {p.Precio}€");

        // Ordenar por categoría, luego por precio
        var multiple = productos.OrderBy(p => p.Categoria).ThenBy(p => p.Precio);

        // ==========================================
        // 4. FIRST, LAST, SINGLE
        // ==========================================
        Console.WriteLine("\n=== FIRST / LAST / SINGLE ===\n");

        Console.WriteLine($"Primero: {numeros.First()}");
        Console.WriteLine($"Último: {numeros.Last()}");
        Console.WriteLine($"Primer par: {numeros.First(n => n % 2 == 0)}");

        // OrDefault: devuelve default si no encuentra (no lanza excepción)
        int? resultado = numeros.FirstOrDefault(n => n > 100);
        Console.WriteLine($"Primer > 100: {resultado}");  // 0 (default de int)

        // ==========================================
        // 5. AGGREGATE (Sum, Average, Count, Min, Max)
        // ==========================================
        Console.WriteLine("\n=== AGGREGATE ===\n");

        Console.WriteLine($"Suma: {numeros.Sum()}");
        Console.WriteLine($"Media: {numeros.Average():F2}");
        Console.WriteLine($"Mínimo: {numeros.Min()}");
        Console.WriteLine($"Máximo: {numeros.Max()}");
        Console.WriteLine($"Total: {numeros.Count}");
        Console.WriteLine($"Pares: {numeros.Count(n => n % 2 == 0)}");

        Console.WriteLine($"\nProducto más caro: {productos.Max(p => p.Precio)}€");
        Console.WriteLine($"Suma total: {productos.Sum(p => p.Precio):F2}€");
        Console.WriteLine($"Media: {productos.Average(p => p.Precio):F2}€");

        // ==========================================
        // 6. GROUPBY (Agrupar)
        // ==========================================
        Console.WriteLine("\n=== GROUPBY (Agrupar) ===\n");

        var porCategoria = productos.GroupBy(p => p.Categoria);

        foreach (var grupo in porCategoria)
        {
            Console.WriteLine($"{grupo.Key} ({grupo.Count()} productos):");
            foreach (var p in grupo)
            {
                Console.WriteLine($"  - {p.Nombre}: {p.Precio}€");
            }
            Console.WriteLine($"  Subtotal: {grupo.Sum(p => p.Precio):F2}€\n");
        }

        // ==========================================
        // 7. DISTINCT, TAKE, SKIP
        // ==========================================
        Console.WriteLine("=== DISTINCT / TAKE / SKIP ===\n");

        var conRepetidos = new List<int> { 1, 2, 2, 3, 3, 3, 4 };
        Console.WriteLine($"Distintos: {string.Join(", ", conRepetidos.Distinct())}");

        Console.WriteLine($"Primeros 3: {string.Join(", ", numeros.Take(3))}");
        Console.WriteLine($"Saltando 5: {string.Join(", ", numeros.Skip(5))}");
        Console.WriteLine($"Paginación (pág 2, tamaño 3): {string.Join(", ", numeros.Skip(3).Take(3))}");

        // ==========================================
        // 8. ANY, ALL, CONTAINS
        // ==========================================
        Console.WriteLine("\n=== ANY / ALL / CONTAINS ===\n");

        Console.WriteLine($"¿Alguno > 5? {numeros.Any(n => n > 5)}");
        Console.WriteLine($"¿Todos > 0? {numeros.All(n => n > 0)}");
        Console.WriteLine($"¿Contiene 7? {numeros.Contains(7)}");
        Console.WriteLine($"¿Algún producto gratis? {productos.Any(p => p.Precio == 0)}");

        // ==========================================
        // 9. ENCADENAR OPERACIONES (lo más potente de LINQ)
        // ==========================================
        Console.WriteLine("\n=== ENCADENAR OPERACIONES ===\n");

        // Top 3 productos más caros de Electrónica
        var top3Electronica = productos
            .Where(p => p.Categoria == "Electrónica")
            .OrderByDescending(p => p.Precio)
            .Take(3)
            .Select(p => $"{p.Nombre} ({p.Precio}€)");

        Console.WriteLine("Top 3 Electrónica:");
        foreach (var item in top3Electronica)
            Console.WriteLine($"  🏆 {item}");

        // Resumen por categoría: nombre y total
        var resumenCategorias = productos
            .GroupBy(p => p.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(p => p.Precio),
                Cantidad = g.Count()
            })
            .OrderByDescending(r => r.Total);

        Console.WriteLine("\nResumen por categoría:");
        foreach (var r in resumenCategorias)
            Console.WriteLine($"  {r.Categoria}: {r.Cantidad} productos, {r.Total:F2}€");

        // ==========================================
        // 10. TOLIST, TOARRAY, TODICTIONARY
        // ==========================================
        Console.WriteLine("\n=== MATERIALIZAR ===\n");

        // LINQ es lazy (se ejecuta al iterar). Para forzar la ejecución:
        List<int> listaFiltrada = numeros.Where(n => n > 5).ToList();
        int[] arrayFiltrado = numeros.Where(n => n > 5).ToArray();
        Dictionary<string, double> dicPrecios = productos.ToDictionary(p => p.Nombre, p => p.Precio);

        Console.WriteLine($"Lista: {string.Join(", ", listaFiltrada)}");
        Console.WriteLine($"Diccionario - Laptop: {dicPrecios["Laptop"]}€");
    }
}

// Clase auxiliar
record Producto(string Nombre, string Categoria, double Precio);
