
// Este registro reúne los dos medios de comunicación de una persona.
public readonly struct MediosContacto
{
    public string Telefono { get; }
    public string Correo { get; }

    public MediosContacto(string telefono, string correo)
    {
        Telefono = telefono;
        Correo = correo;
    }
}

public class ClsContacto
{
    private static readonly string[] categorias = { "Familia", "Trabajo", "Otro" };

    public string Nombre { get; }
    public MediosContacto Medios { get; }
    public char Categoria { get; }
    public int Edad { get; }
    public bool Favorito { get; }

    private ClsContacto(string nombre, MediosContacto medios, char categoria,
                        int edad, bool favorito)
    {
        Nombre = nombre;
        Medios = medios;
        Categoria = categoria;
        Edad = edad;
        Favorito = favorito;
    }

    // El mismo índice sirve para mostrar la categoría y para ubicar su fila.
    public int FilaCategoria
    {
        get
        {
            if (Categoria == 'F') return 0;
            if (Categoria == 'T') return 1;
            return 2;
        }
    }

    public static string NombreCategoria(int fila)
    {
        return categorias[fila];
    }

    public static ClsContacto LeerContacto()
    {
        string nombre = Program.LeerTexto("Nombre: ");
        string telefono = LeerTelefono();
        string correo = LeerCorreo();
        char categoria = LeerOpcion("Familia (F), trabajo (T) u otro (O): ", "FTO");
        int edad = LeerEdad();
        bool favorito = LeerOpcion("¿Es favorito? (S/N): ", "SN") == 'S';

        MediosContacto medios = new MediosContacto(telefono, correo);
        return new ClsContacto(nombre, medios, categoria, edad, favorito);
    }

    private static string LeerTelefono()
    {
        while (true)
        {
            string telefono = Program.LeerTexto("Teléfono: ");
            string digitos = telefono.StartsWith('+') ? telefono.Substring(1) : telefono;
            bool valido = digitos.Length >= 7 && digitos.Length <= 15;
            foreach (char caracter in digitos)
            {
                if (!char.IsAsciiDigit(caracter))
                {
                    valido = false;
                    break;
                }
            }

            // Se conserva el texto original para mantener el cero o el signo +.
            if (valido) return telefono;
            Console.WriteLine("Ingrese de 7 a 15 dígitos, con un + inicial opcional.");
        }
    }

    private static string LeerCorreo()
    {
        while (true)
        {
            string correo = Program.LeerTexto("Correo: ");
            int arroba = correo.IndexOf('@');
            int punto = correo.LastIndexOf('.');
            bool usuarioValido = arroba > 0 && !correo.StartsWith('.') && !correo.Contains(".@");
            bool dominioValido = punto > arroba + 1 && punto < correo.Length - 1 &&
                                 !correo.Contains("@.");
            bool formatoValido = arroba == correo.LastIndexOf('@') && !correo.Contains("..") &&
                                 !correo.Contains(' ') && !correo.Contains('\t');
            if (usuarioValido && dominioValido && formatoValido)
            {
                return correo;
            }
            Console.WriteLine("Correo inválido. Ejemplo: ana@example.com");
        }
    }

    private static int LeerEdad()
    {
        while (true)
        {
            string texto = Program.LeerTexto("Edad: ");
            if (int.TryParse(texto, out int edad) && edad >= 0 && edad <= 120)
                return edad;

            Console.WriteLine("Edad inválida. Ingrese un entero de 0 a 120.");
        }
    }

    private static char LeerOpcion(string mensaje, string permitidas)
    {
        while (true)
        {
            string texto = Program.LeerTexto(mensaje).ToUpperInvariant();
            if (texto.Length == 1 && permitidas.Contains(texto[0]))
                return texto[0];

            Console.WriteLine("Ingrese una de las letras indicadas.");
        }
    }

    public void Mostrar()
    {
        string grupo = NombreCategoria(FilaCategoria);
        string respuesta = Favorito ? "Sí" : "No";
        Console.WriteLine($"{Nombre} | {Edad} años | {grupo} | Favorito: {respuesta}");
        Console.WriteLine($"  {Medios.Telefono} | {Medios.Correo}");
    }
}
