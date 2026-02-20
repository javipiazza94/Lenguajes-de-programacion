/// =============================================================
/// LECCIÓN: HERENCIA EN C#
/// Conceptos: base, override, virtual, abstract, sealed, polimorfismo
/// =============================================================

// ---------- CLASE BASE ----------
class Animal
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public Animal(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    // 'virtual' permite que las clases hijas lo sobreescriban
    public virtual void HacerSonido()
    {
        Console.WriteLine($"{Nombre} hace un sonido genérico");
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad} años");
    }
}

// ---------- CLASE HIJA: PERRO ----------
class Perro : Animal
{
    public string Raza { get; set; }

    // Llamamos al constructor del padre con 'base'
    public Perro(string nombre, int edad, string raza) : base(nombre, edad)
    {
        Raza = raza;
    }

    // Sobreescribimos el método del padre con 'override'
    public override void HacerSonido()
    {
        Console.WriteLine($"{Nombre} dice: ¡Guau guau!");
    }

    public void BuscarPelota()
    {
        Console.WriteLine($"{Nombre} busca la pelota 🎾");
    }
}

// ---------- CLASE HIJA: GATO ----------
class Gato : Animal
{
    public bool EsCallejero { get; set; }

    public Gato(string nombre, int edad, bool esCallejero) : base(nombre, edad)
    {
        EsCallejero = esCallejero;
    }

    public override void HacerSonido()
    {
        Console.WriteLine($"{Nombre} dice: ¡Miau!");
    }

    public void Ronronear()
    {
        Console.WriteLine($"{Nombre} está ronroneando... 😺");
    }
}

// ---------- CLASE ABSTRACTA ----------
// No se puede instanciar directamente, solo heredar
abstract class Vehiculo
{
    public string Marca { get; set; }

    public Vehiculo(string marca)
    {
        Marca = marca;
    }

    // Método abstracto: las clases hijas DEBEN implementarlo
    public abstract void Arrancar();

    // Método normal: las clases hijas lo heredan tal cual
    public void Mostrar()
    {
        Console.WriteLine($"Vehículo: {Marca}");
    }
}

class Coche : Vehiculo
{
    public Coche(string marca) : base(marca) { }

    public override void Arrancar()
    {
        Console.WriteLine($"{Marca}: Brrrummm! 🚗");
    }
}

class Moto : Vehiculo
{
    public Moto(string marca) : base(marca) { }

    public override void Arrancar()
    {
        Console.WriteLine($"{Marca}: Vroooom! 🏍️");
    }
}

// ---------- CLASE SELLADA (no se puede heredar) ----------
sealed class Constantes
{
    public static double PI = 3.14159;
    public static double E = 2.71828;
}

// ---------- PROGRAMA PRINCIPAL ----------
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== HERENCIA BÁSICA ===\n");

        Perro miPerro = new Perro("Rex", 5, "Pastor Alemán");
        Gato miGato = new Gato("Michi", 3, false);

        miPerro.MostrarInfo();      // Método heredado del padre
        miPerro.HacerSonido();      // Método sobreescrito
        miPerro.BuscarPelota();     // Método propio

        Console.WriteLine();

        miGato.MostrarInfo();
        miGato.HacerSonido();
        miGato.Ronronear();

        Console.WriteLine("\n=== POLIMORFISMO ===\n");

        // Podemos tratar a todos como 'Animal'
        Animal[] animales = { miPerro, miGato, new Perro("Luna", 2, "Labrador") };

        foreach (Animal animal in animales)
        {
            animal.HacerSonido(); // Cada uno ejecuta su propia versión
        }

        Console.WriteLine("\n=== CLASES ABSTRACTAS ===\n");

        // Vehiculo v = new Vehiculo("Test"); // ERROR: no se puede instanciar
        Coche coche = new Coche("Toyota");
        Moto moto = new Moto("Yamaha");

        Vehiculo[] vehiculos = { coche, moto };
        foreach (Vehiculo v in vehiculos)
        {
            v.Mostrar();
            v.Arrancar();
        }

        Console.WriteLine("\n=== CLASE SELLADA ===\n");
        Console.WriteLine($"PI = {Constantes.PI}");
    }
}
