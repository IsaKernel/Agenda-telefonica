public class ClsAgenda
{
    private readonly ClsContacto[] contactos = new ClsContacto[100];
    private int cantidad = 0;

    public void Registrar()
    {
        if (cantidad == contactos.Length)
        {
            Console.WriteLine("Agenda llena. Se alcanzó el límite de 100 contactos.");
            return;
        }

        // La ficha solo ocupa un espacio después de validar todos sus datos.
        ClsContacto nuevo = ClsContacto.LeerContacto();
        contactos[cantidad] = nuevo;
        cantidad++;
        Console.WriteLine($"Contacto registrado: {nuevo.Nombre}. Total: {cantidad}.");
    }

    public void Visualizar()
    {
        if (cantidad == 0)
            Console.WriteLine("La agenda está vacía.");

        for (int i = 0; i < cantidad; i++)
            contactos[i].Mostrar();
    }

    public void Consultar()
    {
        string criterio = Program.LeerTexto("Nombre o parte del nombre: ");
        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase))
            {
                contactos[i].Mostrar();
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("No se encontraron coincidencias.");
    }

    public void MostrarReporte()
    {
        // Filas: familia, trabajo y otro. Columnas: favoritos y no favoritos.
        // La matriz empieza en cero cada vez que se solicita el reporte.
        int[,] resumen = new int[3, 2];
        for (int i = 0; i < cantidad; i++)
        {
            int fila = contactos[i].FilaCategoria;
            int columna = contactos[i].Favorito ? 0 : 1;
            resumen[fila, columna]++;
        }

        int favoritos = 0;
        Console.WriteLine("Categoría   Favoritos   No favoritos");
        for (int fila = 0; fila < resumen.GetLength(0); fila++)
        {
            favoritos += resumen[fila, 0];
            string categoria = ClsContacto.NombreCategoria(fila);
            Console.WriteLine($"{categoria,-12}{resumen[fila, 0],8}{resumen[fila, 1],15}");
        }

        double porcentaje = 0;
        if (cantidad > 0)
            porcentaje = favoritos * 100.0 / cantidad;

        Console.WriteLine($"Total: {cantidad} | Favoritos: {favoritos} ({porcentaje:F2} %)");
    }
}
