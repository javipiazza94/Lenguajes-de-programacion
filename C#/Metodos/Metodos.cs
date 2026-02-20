/// =============================================================
/// LECCIÓN: MÉTODOS EN C#
/// Conceptos: Parámetros, retorno, sobrecarga, params, ref, out
/// =============================================================

class Metodos
{
    static void Main(string[] args)
    {
        // 1. Método sin retorno (void)
        Saludar("Javi");

        // 2. Método con retorno
        int resultado = Sumar(5, 3);
        Console.WriteLine($"5 + 3 = {resultado}");

        // 3. Método con valor por defecto
        MostrarInfo("Carlos");
        MostrarInfo("María", 25);

        // 4. Sobrecarga de métodos (mismo nombre, distintos parámetros)
        Console.WriteLine($"Área del cuadrado: {CalcularArea(5)}");
        Console.WriteLine($"Área del rectángulo: {CalcularArea(5, 3)}");
        Console.WriteLine($"Área del círculo: {CalcularArea(2.5)}");

        // 5. Params (número variable de argumentos)
        int suma = SumarTodos(1, 2, 3, 4, 5);
        Console.WriteLine($"Suma de 1+2+3+4+5 = {suma}");

        // 6. Ref (pasar por referencia)
        int numero = 10;
        Duplicar(ref numero);
        Console.WriteLine($"Después de duplicar: {numero}"); // 20

        // 7. Out (retornar múltiples valores)
        Dividir(10, 3, out int cociente, out int resto);
        Console.WriteLine($"10 / 3 = {cociente}, resto = {resto}");

        // 8. Método recursivo
        Console.WriteLine($"Factorial de 5: {Factorial(5)}");
    }

    // Método void
    static void Saludar(string nombre)
    {
        Console.WriteLine($"¡Hola, {nombre}!");
    }

    // Método con retorno
    static int Sumar(int a, int b)
    {
        return a + b;
    }

    // Método con parámetro por defecto
    static void MostrarInfo(string nombre, int edad = 18)
    {
        Console.WriteLine($"{nombre} tiene {edad} años");
    }

    // Sobrecarga: cuadrado
    static double CalcularArea(double lado)
    {
        return lado * lado;
    }

    // Sobrecarga: rectángulo
    static double CalcularArea(double ancho, double alto)
    {
        return ancho * alto;
    }

    // Sobrecarga: círculo (con PI)
    static double CalcularArea(double radio, bool esCirculo = false)
    {
        return Math.PI * radio * radio;
    }

    // Params: acepta cualquier cantidad de argumentos
    static int SumarTodos(params int[] numeros)
    {
        int total = 0;
        foreach (int n in numeros)
        {
            total += n;
        }
        return total;
    }

    // Ref: modifica la variable original
    static void Duplicar(ref int valor)
    {
        valor *= 2;
    }

    // Out: devuelve múltiples valores
    static void Dividir(int dividendo, int divisor, out int cociente, out int resto)
    {
        cociente = dividendo / divisor;
        resto = dividendo % divisor;
    }

    // Recursividad
    static int Factorial(int n)
    {
        if (n <= 1) return 1;
        return n * Factorial(n - 1);
    }
}
