/// =============================================================
/// LECCIÓN: CLASES EN C#
/// Conceptos: Propiedades, constructores, métodos, encapsulación,
///            static, this, ToString, sobrecarga de constructores
/// =============================================================

// ==========================================================
// CLASE 1: Coche (ejemplo básico de POO)
// ==========================================================
class Coche
{
    // --- PROPIEDADES CON ENCAPSULACIÓN ---
    // Atributos privados (solo accesibles dentro de la clase)
    private string _marca;
    private string _modelo;
    private int _año;
    private double _kilometros;

    // Propiedades públicas (acceso controlado desde fuera)
    public string Marca
    {
        get { return _marca; }
        set { _marca = value; }   // set permite modificar
    }

    public string Modelo
    {
        get { return _modelo; }
        set { _modelo = value; }
    }

    public int Año
    {
        get { return _año; }
        set
        {
            // Validación en el setter
            if (value < 1886 || value > DateTime.Now.Year + 1)
                throw new ArgumentException("Año no válido");
            _año = value;
        }
    }

    // Propiedad de solo lectura (sin set)
    public int Antigüedad => DateTime.Now.Year - _año;

    // Propiedad auto-implementada (forma corta, la más común)
    public string Color { get; set; } = "Sin color";  // Valor por defecto

    // Propiedad con solo getter (inmutable)
    public double Kilometros
    {
        get { return _kilometros; }
        private set { _kilometros = value; }   // private set: solo la clase puede modificar
    }

    // --- CONSTRUCTORES ---
    // Constructor completo
    public Coche(string marca, string modelo, int año, string color)
    {
        _marca = marca;
        _modelo = modelo;
        Año = año;          // Usa la propiedad (pasa por la validación)
        Color = color;
        _kilometros = 0;
    }

    // Sobrecarga de constructor (menos parámetros)
    public Coche(string marca, string modelo, int año)
        : this(marca, modelo, año, "Blanco")  // Llama al constructor completo
    {
    }

    // Constructor por defecto
    public Coche()
        : this("Desconocido", "Desconocido", 2024, "Sin color")
    {
    }

    // --- MÉTODOS ---
    public void Conducir(double km)
    {
        if (km < 0) throw new ArgumentException("Los km no pueden ser negativos");
        _kilometros += km;
        Console.WriteLine($"  🚗 {Marca} {Modelo} ha recorrido {km}km (total: {_kilometros}km)");
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"  {Marca} {Modelo} ({Año}) - {Color} - {Kilometros}km - {Antigüedad} años");
    }

    // Sobrescribir ToString (lo que se muestra con Console.WriteLine)
    public override string ToString()
    {
        return $"{Marca} {Modelo} ({Año}, {Color})";
    }
}

// ==========================================================
// CLASE 2: CuentaBancaria (encapsulación + métodos)
// ==========================================================
class CuentaBancaria
{
    // Propiedad estática: compartida por TODAS las instancias
    private static int _contadorCuentas = 0;

    // Propiedades de instancia
    public int NumeroCuenta { get; }
    public string Titular { get; set; }
    public decimal Saldo { get; private set; }

    public CuentaBancaria(string titular, decimal saldoInicial = 0)
    {
        _contadorCuentas++;
        NumeroCuenta = _contadorCuentas;
        Titular = titular;
        Saldo = saldoInicial;
    }

    public void Ingresar(decimal cantidad)
    {
        if (cantidad <= 0)
        {
            Console.WriteLine("  ❌ La cantidad debe ser positiva");
            return;
        }
        Saldo += cantidad;
        Console.WriteLine($"  ✅ Ingreso de {cantidad}€. Saldo: {Saldo}€");
    }

    public void Retirar(decimal cantidad)
    {
        if (cantidad <= 0)
        {
            Console.WriteLine("  ❌ La cantidad debe ser positiva");
            return;
        }
        if (cantidad > Saldo)
        {
            Console.WriteLine($"  ❌ Saldo insuficiente ({Saldo}€ disponibles)");
            return;
        }
        Saldo -= cantidad;
        Console.WriteLine($"  ✅ Retiro de {cantidad}€. Saldo: {Saldo}€");
    }

    public void Transferir(CuentaBancaria destino, decimal cantidad)
    {
        if (cantidad > Saldo)
        {
            Console.WriteLine("  ❌ Saldo insuficiente para la transferencia");
            return;
        }
        Saldo -= cantidad;
        destino.Saldo += cantidad;
        Console.WriteLine($"  ✅ Transferencia de {cantidad}€ a {destino.Titular}. Tu saldo: {Saldo}€");
    }

    // Método estático: se llama con CuentaBancaria.TotalCuentas()
    public static int TotalCuentas()
    {
        return _contadorCuentas;
    }

    public override string ToString()
    {
        return $"Cuenta #{NumeroCuenta} ({Titular}): {Saldo}€";
    }
}

// ==========================================================
// CLASE 3: Estudiante (array de objetos)
// ==========================================================
class Estudiante
{
    public string Nombre { get; set; }
    public double[] Notas { get; set; }

    public Estudiante(string nombre, double[] notas)
    {
        Nombre = nombre;
        Notas = notas;
    }

    public double NotaMedia()
    {
        double suma = 0;
        foreach (double nota in Notas)
            suma += nota;
        return suma / Notas.Length;
    }

    public bool Aprobado() => NotaMedia() >= 5.0;

    public override string ToString()
    {
        return $"{Nombre}: [{string.Join(", ", Notas)}] → Media: {NotaMedia():F1} {(Aprobado() ? "✅" : "❌")}";
    }
}

// ==========================================================
// PROGRAMA PRINCIPAL
// ==========================================================
class Program
{
    static void Main(string[] args)
    {
        // ==========================================
        // 1. CREAR OBJETOS (instanciar)
        // ==========================================
        Console.WriteLine("=== CREAR OBJETOS ===\n");

        Coche coche1 = new Coche("Toyota", "Corolla", 2020, "Rojo");
        Coche coche2 = new Coche("Ford", "Focus", 2018);     // Usa constructor con 3 params
        Coche coche3 = new Coche();                            // Usa constructor por defecto

        coche1.MostrarInfo();
        coche2.MostrarInfo();
        coche3.MostrarInfo();

        // ==========================================
        // 2. LLAMAR MÉTODOS
        // ==========================================
        Console.WriteLine("\n=== MÉTODOS ===\n");

        coche1.Conducir(150);
        coche1.Conducir(80);
        Console.WriteLine($"  Km totales: {coche1.Kilometros}");

        // ==========================================
        // 3. TOSTRING
        // ==========================================
        Console.WriteLine("\n=== TOSTRING ===\n");

        // Console.WriteLine llama automáticamente a ToString()
        Console.WriteLine($"  {coche1}");
        Console.WriteLine($"  {coche2}");

        // ==========================================
        // 4. PROPIEDAD CALCULADA
        // ==========================================
        Console.WriteLine("\n=== PROPIEDAD CALCULADA ===\n");

        Console.WriteLine($"  {coche1.Marca} tiene {coche1.Antigüedad} años de antigüedad");

        // ==========================================
        // 5. ENCAPSULACIÓN (CuentaBancaria)
        // ==========================================
        Console.WriteLine("\n=== ENCAPSULACIÓN ===\n");

        CuentaBancaria cuenta1 = new CuentaBancaria("Javi", 1000);
        CuentaBancaria cuenta2 = new CuentaBancaria("María", 500);

        Console.WriteLine($"  {cuenta1}");
        Console.WriteLine($"  {cuenta2}");

        Console.WriteLine();
        cuenta1.Ingresar(200);
        cuenta1.Retirar(50);
        cuenta1.Retirar(5000);     // Error: saldo insuficiente
        cuenta1.Transferir(cuenta2, 300);

        Console.WriteLine();
        Console.WriteLine($"  {cuenta1}");
        Console.WriteLine($"  {cuenta2}");

        // ==========================================
        // 6. MIEMBROS ESTÁTICOS
        // ==========================================
        Console.WriteLine("\n=== STATIC ===\n");

        // Los miembros estáticos pertenecen a la CLASE, no a los objetos
        Console.WriteLine($"  Total cuentas creadas: {CuentaBancaria.TotalCuentas()}");

        CuentaBancaria cuenta3 = new CuentaBancaria("Pedro");
        Console.WriteLine($"  Después de crear otra: {CuentaBancaria.TotalCuentas()}");

        // ==========================================
        // 7. ARRAY DE OBJETOS
        // ==========================================
        Console.WriteLine("\n=== ARRAY DE OBJETOS ===\n");

        Estudiante[] clase = {
            new Estudiante("Ana",   new double[] { 8.5, 7.0, 9.0 }),
            new Estudiante("Luis",  new double[] { 4.0, 5.5, 3.0 }),
            new Estudiante("Marta", new double[] { 9.5, 10.0, 8.5 }),
            new Estudiante("Pablo", new double[] { 6.0, 4.5, 5.0 })
        };

        Console.WriteLine("Resultados de la clase:");
        foreach (Estudiante est in clase)
        {
            Console.WriteLine($"  {est}");
        }

        // Contar aprobados
        int aprobados = 0;
        foreach (Estudiante est in clase)
            if (est.Aprobado()) aprobados++;

        Console.WriteLine($"\n  Aprobados: {aprobados}/{clase.Length}");

        // Mejor nota media
        Estudiante mejor = clase[0];
        foreach (Estudiante est in clase)
            if (est.NotaMedia() > mejor.NotaMedia()) mejor = est;

        Console.WriteLine($"  Mejor alumno: {mejor.Nombre} ({mejor.NotaMedia():F1})");

        // ==========================================
        // 8. THIS (referencia al objeto actual)
        // ==========================================
        Console.WriteLine("\n=== THIS ===\n");

        // 'this' se refiere al objeto en el que estamos
        // Se usa cuando el parámetro tiene el mismo nombre que la propiedad
        // Ejemplo: this.nombre = nombre;
        // También para encadenar constructores: this(param1, param2)
        Console.WriteLine("  'this' se usa en constructores y métodos");
        Console.WriteLine("  para referirse al objeto actual");
        Console.WriteLine("  Ej: public Coche(string marca) { this._marca = marca; }");
    }
}
