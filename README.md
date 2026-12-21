# Agenda telefónica en C#

Práctica 1 de Estructura de Datos. La agenda admite hasta 100 contactos y conserva las fichas en memoria hasta que termina la sesión.

## Ejecución

Abre en Visual Studio Code la carpeta que contiene el archivo `.csproj`. Desde la terminal de esa carpeta ejecuta `dotnet run`. Introduce cada respuesta por separado y pulsa Enter. Para ver la versión del SDK que utiliza tu equipo, ejecuta `dotnet --version` antes de abrir la agenda.

Si recibiste solo los archivos fuente, cópialos a la carpeta de un proyecto de consola de C# ya creado. Sustituye el archivo de ejemplo `Program.cs` por el de la agenda. Las pruebas de referencia se hicieron en Linux con el SDK .NET 10.0.100.

## Organización del código

- `Program.cs` crea la agenda y controla el menú y la lectura de texto.
- `ClsContacto.cs` define la estructura MediosContacto y valida los datos antes de crear cada ficha.
- `ClsAgenda.cs` administra el vector de contactos, busca por nombre y genera una matriz de tres categorías y dos condiciones de favorito.

## Datos de prueba

Selecciona la opción 1 para cada persona y mantén la misma sesión hasta terminar las seis comprobaciones.

| Nombre | Teléfono | Correo | Categoría | Edad | Favorito |
|---|---|---|---|---|---|
| Ana | 0990000001 | ana@example.com | F | 22 | S |
| Luis | 0990000002 | luis@example.com | F | 30 | N |
| Eva | 0990000003 | eva@example.com | T | 28 | S |

## Las seis figuras del anexo 2

1. **Registro de Ana.** Al llegar a la edad escribe `abc`. Comprueba que el programa rechaza la entrada y pide de nuevo la edad. Escribe `22` y completa el registro con `S`. La primera captura debe mostrar el aviso y la confirmación de un solo contacto. En el video también se prueba `121` antes de ingresar `22` para demostrar la validación del límite superior.
2. **Visualización.** Registra a Luis y a Eva con la opción 1. Elige 2 y comprueba que aparecen Ana, Luis y Eva en ese orden, con el cero inicial de sus teléfonos.
3. **Búsqueda parcial.** Elige 3 y escribe `LU`. Debe aparecer Luis.
4. **Consulta sin coincidencias.** Vuelve a elegir 3 y escribe `Zoe`. Debe aparecer el aviso de que no se encontraron coincidencias.
5. **Reporte.** Elige 4 dos veces. En ambas consultas, Familia debe mostrar un favorito y un no favorito, Trabajo un favorito y ningún no favorito, y Otro dos ceros. Deben aparecer dos favoritos de tres contactos (66,67 %). El separador decimal depende de la configuración regional.
6. **Cierre.** Elige 5 al final. Comprueba que aparece «Agenda cerrada. Fin de la sesión.».

## Uso de inteligencia artificial

ChatGPT generó el código de la agenda a partir de los requisitos de la práctica y ayudó a preparar las pruebas de referencia. Las instrucciones principales fueron emplear clases con encapsulamiento, una estructura para los medios de contacto, un vector de fichas, una matriz de conteo y validaciones de entrada.
