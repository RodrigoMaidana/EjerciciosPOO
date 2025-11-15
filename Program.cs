using System;
class Instancia
{
    protected string nombre;
    protected string version;
     protected string sistemaOperativo;
    protected int estado; // 0 = down, 1 = up

    public Instancia() { }

    public Instancia(string nombre, string version, string sistemaOperativo)
    {
        this.nombre = nombre;
        this.version = version;
        this.sistemaOperativo = sistemaOperativo;
        this.estado = 0;
    }

    public void CambiarEstado(int nuevo)
    {
        estado = nuevo;
    }


    public virtual void Levantar()
    {
        CambiarEstado(1);
        Console.WriteLine($"[{nombre}] Instancia levantada.");
    }

    public virtual void Bajar()
    {
        CambiarEstado(0);
        Console.WriteLine($"[{nombre}] Instancia bajada.");
    }
}

class ProcesoDatos : Instancia
{
    private string datosOrigen;
    private string datosFin;

    public ProcesoDatos(string nombre, string version, string sistemaOperativo, string datosOrigen, string datosFin) : base(nombre, version, sistemaOperativo)
    {
        this.datosOrigen = datosOrigen;
        this.datosFin = datosFin;
    }

    public override void Levantar()
    {
        if (!string.IsNullOrEmpty(datosOrigen) && !string.IsNullOrEmpty(datosFin))
        {
            CambiarEstado(1);
            Console.WriteLine($"[PROCESO {nombre}] Levantada correctamente.");
            Console.WriteLine($"Acceso OK a datos de origen: {datosOrigen}");
            Console.WriteLine($"Acceso OK a datos de fin: {datosFin}");
        }
        else
        {
            Console.WriteLine($"[PROCESO {nombre}] ERROR: No se encontraron rutas de datos.");
        }
    }
}


class Aplicacion : Instancia
{
    private string lenguaje;
    private string versionLenguaje;
    private string baseDatos;

    public Aplicacion(string nombre, string version, string sistemaOperativo, string lenguaje, string versionLenguaje, string baseDatos) : base(nombre, version, sistemaOperativo)
    {
        this.lenguaje = lenguaje;
        this.versionLenguaje = versionLenguaje;
        this.baseDatos = baseDatos;
    }

    public override void Levantar()
    {
        if (!string.IsNullOrEmpty(lenguaje) &&
            !string.IsNullOrEmpty(versionLenguaje) &&
            !string.IsNullOrEmpty(baseDatos))
        {
            CambiarEstado(1);
            Console.WriteLine($"[APP {nombre}] Levantada correctamente.");
            Console.WriteLine($"Lenguaje instalado: {lenguaje} (v{versionLenguaje})");
            Console.WriteLine($"Acceso correcto a la base de datos: {baseDatos}");
        }
        else
        {
            Console.WriteLine($"[APP {nombre}] ERROR: Configuración incompleta.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Instancia[] maquinas =
        {
            new ProcesoDatos("Proc-1", "1.0", "Linux", "/origen/db1", "/fin/db2"),
            new ProcesoDatos("Proc-2", "1.1", "Debian", "/origen/data", "/fin/storage"),
            new Aplicacion("App-1", "2.0", "Windows", "C#", "8.0", "sql://mainDB"),
            new Aplicacion("App-2", "3.1", "Ubuntu", "Java", "17", "mysql://cloudDB")
        };

        foreach (var m in maquinas)
        {
            m.Levantar();
            Console.WriteLine();
            m.Bajar();
            Console.WriteLine("-----------------------------");
        }

        Console.ReadKey();
    }
}

