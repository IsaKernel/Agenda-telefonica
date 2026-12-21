// El menú utiliza la misma agenda hasta que la persona elige salir.
public class Program
{
    public static void Main()
    {
        ClsAgenda agenda = new ClsAgenda();

        try
        {
            while (true)
            {
                Console.WriteLine("AGENDA TELEFÓNICA");
                Console.WriteLine("1. Registrar       2. Visualizar       3. Consultar");
                Console.WriteLine("4. Ver reporte     5. Salir");
                string opcion = LeerTexto("Opción: ");

                switch (opcion)
                {
                    case "1":
                        agenda.Registrar();
                        break;
                    case "2":
                        agenda.Visualizar();
                        break;
                    case "3":
                        agenda.Consultar();
                        break;
                    case "4":
                        agenda.MostrarReporte();
                        break;
                    case "5":
                        Console.WriteLine("Agenda cerrada. Fin de la sesión.");
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Elija del 1 al 5.");
                        break;
                }
                Console.WriteLine();
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Se cerró la entrada. Fin de la sesión.");
        }
    }

    public static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null)
                throw new EndOfStreamException();

            if (!string.IsNullOrWhiteSpace(texto))
                return texto.Trim();

            Console.WriteLine("El campo es obligatorio.");
        }
    }
}
