/// =============================================================
/// LECCIÓN: INTERFACES EN C#
/// Conceptos: Definir interfaz, implementar, herencia múltiple
/// =============================================================

// ---------- INTERFACES ----------
// Una interfaz define un "contrato": qué métodos debe tener una clase

interface IVolador
{
    void Volar();
    double AlturaMaxima { get; }
}

interface INadador
{
    void Nadar();
}

interface ITerrestre
{
    void Caminar();
}

// ---------- IMPLEMENTACIÓN ----------

// Una clase puede implementar MÚLTIPLES interfaces (herencia múltiple)
class Pato : IVolador, INadador, ITerrestre
{
    public string Nombre { get; set; }
    public double AlturaMaxima => 1000;  // Propiedad de la interfaz

    public Pato(string nombre)
    {
        Nombre = nombre;
    }

    public void Volar()
    {
        Console.WriteLine($"{Nombre}: ¡Estoy volando! 🦆✈️");
    }

    public void Nadar()
    {
        Console.WriteLine($"{Nombre}: ¡Estoy nadando! 🦆🌊");
    }

    public void Caminar()
    {
        Console.WriteLine($"{Nombre}: ¡Estoy caminando! 🦆🚶");
    }
}

class Avion : IVolador
{
    public string Modelo { get; set; }
    public double AlturaMaxima => 12000;

    public Avion(string modelo)
    {
        Modelo = modelo;
    }

    public void Volar()
    {
        Console.WriteLine($"Avión {Modelo} volando a {AlturaMaxima}m ✈️");
    }
}

class Pez : INadador
{
    public string Especie { get; set; }

    public Pez(string especie)
    {
        Especie = especie;
    }

    public void Nadar()
    {
        Console.WriteLine($"El {Especie} está nadando 🐟");
    }
}

// ---------- PROGRAMA PRINCIPAL ----------
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== INTERFACES BÁSICAS ===\n");

        Pato donald = new Pato("Donald");
        donald.Volar();
        donald.Nadar();
        donald.Caminar();

        Console.WriteLine("\n=== POLIMORFISMO CON INTERFACES ===\n");

        // Podemos agrupar objetos distintos que comparten la misma interfaz
        IVolador[] voladores = { donald, new Avion("Boeing 737") };

        foreach (IVolador v in voladores)
        {
            v.Volar();
            Console.WriteLine($"  Altura máxima: {v.AlturaMaxima}m");
        }

        Console.WriteLine();

        INadador[] nadadores = { donald, new Pez("Salmón"), new Pez("Atún") };

        foreach (INadador n in nadadores)
        {
            n.Nadar();
        }

        Console.WriteLine("\n=== COMPROBAR SI IMPLEMENTA UNA INTERFAZ ===\n");

        // Usar 'is' para comprobar
        object miObjeto = donald;
        if (miObjeto is IVolador volador)
        {
            Console.WriteLine("¡Donald puede volar!");
            volador.Volar();
        }

        if (miObjeto is INadador)
        {
            Console.WriteLine("¡Donald puede nadar!");
        }

        if (miObjeto is ITerrestre)
        {
            Console.WriteLine("¡Donald puede caminar!");
        }
    }
}
