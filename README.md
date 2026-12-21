# Agenda telefónica en C#

Práctica 1 de Estructura de Datos. Es una aplicación de consola que permite registrar contactos, listarlos, buscarlos por nombre y obtener un reporte por categoría. Admite hasta 100 contactos y los conserva en memoria mientras dura la sesión.

## Cómo funciona

Al iniciar, el programa crea una sola agenda y muestra el menú. Después de cada operación vuelve al menú, hasta que eliges salir.

| Opción | Acción | Qué hace |
|---|---|---|
| 1 | Registrar | Pide los datos, los valida uno por uno y guarda el contacto. |
| 2 | Visualizar | Muestra todos los contactos en el orden en que se registraron. |
| 3 | Consultar | Busca por nombre completo o parcial, sin distinguir mayúsculas de minúsculas. Las tildes sí se distinguen. |
| 4 | Ver reporte | Cuenta favoritos y no favoritos por categoría y calcula el porcentaje de favoritos. |
| 5 | Salir | Termina la sesión. |

### Registro y validaciones

Si un dato no es válido, el programa muestra un aviso y lo vuelve a pedir, sin perder los anteriores. El contacto se guarda solo cuando todos los datos son correctos.

| Dato | Regla |
|---|---|
| Todos | Obligatorios. Se eliminan los espacios del inicio y del final. |
| Teléfono | De 7 a 15 dígitos, con un `+` inicial opcional. Se guarda como texto para conservar los ceros. |
| Correo | Un solo `@`, con texto antes y un punto en el dominio. Sin espacios ni puntos seguidos. Es una validación básica del formato. |
| Categoría | `F` (familia), `T` (trabajo) u `O` (otro). |
| Edad | Número entero de 0 a 120. |
| Favorito | `S` o `N`. |

Las letras de categoría y favorito se aceptan en mayúscula o minúscula. Si ya hay 100 contactos, la opción 1 avisa que la agenda está llena y no pide datos.

### Reporte

El reporte usa una matriz de 3 × 2 que se calcula de nuevo en cada consulta, por lo que consultarlo varias veces no duplica los conteos.

| Fila | Categoría | Columna 0 | Columna 1 |
|---|---|---|---|
| 0 | Familia | Favoritos | No favoritos |
| 1 | Trabajo | Favoritos | No favoritos |
| 2 | Otro | Favoritos | No favoritos |

El porcentaje es `favoritos × 100 / total`. Si la agenda está vacía, es 0.

## Organización del código

| Archivo | Responsabilidad |
|---|---|
| `Program.cs` | Crea la agenda, controla el menú y lee los textos obligatorios. |
| `ClsContacto.cs` | Define la estructura `MediosContacto` (teléfono y correo) y la clase `ClsContacto`, que lee, valida y muestra cada ficha. |
| `ClsAgenda.cs` | Administra el vector de contactos, las búsquedas y el reporte. |

Conceptos aplicados:

- **Encapsulamiento:** el vector y el contador son privados, y las propiedades de un contacto son de solo lectura.
- **Estructura:** `MediosContacto` agrupa los dos medios de comunicación.
- **Vector:** `ClsContacto[100]` almacena las fichas.
- **Matriz:** `int[3, 2]` resume los contactos por categoría y favorito.

## Cómo abrir y ejecutar el programa

El proyecto usa **.NET 11**. Necesitas tener instalados el [SDK de .NET 11](https://dotnet.microsoft.com/download/dotnet/11.0) y [Visual Studio Code](https://code.visualstudio.com/).

1. Abre Visual Studio Code.
2. Entra en **Archivo > Abrir carpeta** y elige la carpeta donde está el archivo `.csproj`.
3. Abre la terminal en **Terminal > Nuevo terminal**.
4. Escribe este comando y pulsa Enter:

   ```bash
   dotnet run
   ```
5. Cuando aparezca el menú, escribe el número de una opción y pulsa Enter.


## Datos de prueba

Usa la opción 1 para cada persona y mantén la misma sesión hasta terminar las seis comprobaciones.

| Nombre | Teléfono | Correo | Categoría | Edad | Favorito |
|---|---|---|---|---|---|
| Ana | 0990000001 | ana@example.com | F | 22 | S |
| Luis | 0990000002 | luis@example.com | F | 30 | N |
| Eva | 0990000003 | eva@example.com | T | 28 | S |

## Las seis figuras del anexo 2

1. **Registro de Ana.** Al llegar a la edad, escribo `abc` y compruebo que el programa la rechaza y me la pide de nuevo. Escribo `22` y completo el registro con `S`. En la captura muestro el aviso y la confirmación de un solo contacto. En el video también pruebo `121` antes de `22` para demostrar el límite superior.
2. **Visualización.** Registro a Luis y a Eva con la opción 1. Elijo 2 y compruebo que aparecen Ana, Luis y Eva en ese orden, con el cero inicial de sus teléfonos.
3. **Búsqueda parcial.** Elijo 3 y escribo `LU`. Compruebo que aparece Luis.
4. **Consulta sin coincidencias.** Vuelvo a elegir 3 y escribo `Zoe`. Compruebo que el programa indica que no se encontraron coincidencias.
5. **Reporte.** Elijo 4 dos veces. En ambas compruebo que Familia muestra un favorito y un no favorito; Trabajo, un favorito y ningún no favorito; y Otro, dos ceros. Obtengo dos favoritos de tres contactos (66,67 %). El separador decimal depende de la configuración regional.
6. **Cierre.** Elijo 5 y compruebo que aparece «Agenda cerrada. Fin de la sesión.».

## Uso de inteligencia artificial

Se utilizó **Antigravity** para generar el código de la agenda a partir de los requisitos de la práctica y para ayudar a preparar las pruebas de referencia.

Las instrucciones principales, resumidas, fueron:

1. **Aplicación:** crear una agenda telefónica de consola en C# con un menú para registrar, visualizar, consultar, ver un reporte y salir.
2. **Diseño:** usar clases con encapsulamiento y separar el menú, el contacto y la agenda.
3. **Estructuras de datos:** usar una estructura para teléfono y correo, un vector de 100 fichas y una matriz para contar por categoría y favorito.
4. **Validaciones:** exigir todos los campos y comprobar teléfono, correo, categoría, edad y favorito, repitiendo la pregunta ante un error.
5. **Pruebas:** preparar datos y pasos para comprobar el registro, la visualización, la búsqueda, el reporte y el cierre.
