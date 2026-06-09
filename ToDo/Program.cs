List<Tarea> ToDo = new List<Tarea>();
Console.Write("Ingrese la cantidad de tareas que desea cargar: ");
int cantTareas = SolicitarCantidadDeTareas();
CrearTareas(ToDo, cantTareas);
MostrarTareas(ToDo);

int SolicitarCantidadDeTareas()
{
    string? cantTareasText;
    int cantTareas;
    bool isValido;
    do
    {
        cantTareasText = Console.ReadLine();
        isValido = !int.TryParse(cantTareasText, out cantTareas);
        if (!isValido)
        {
            Console.WriteLine("Debe ingresar una cantidad válida.");
List<Tarea> tareasPendientes = new List<Tarea>();
List<Tarea> tareasRealizadas = new List<Tarea>();

Console.Write("Ingrese la cantidad de tareas que desea cargar: ");
int cantTareas = SolicitarCantidadDeTareas();

CrearTareas(tareasPendientes, cantTareas);

int opcion;

do
{
    opcion = menu();

    switch (opcion)
    {
        case 1:
            Console.WriteLine();
            Console.WriteLine("TAREAS PENDIENTES:");
            MostrarTareas(tareasPendientes);
            break;

        case 2:
            MarcarTareaComoRealizada(tareasPendientes, tareasRealizadas);
            break;

        case 3:
            BuscarTareaPorDescripcion(tareasPendientes);
            break;

        case 4:
            Console.WriteLine();
            Console.WriteLine("TAREAS PENDIENTES:");
            MostrarTareas(tareasPendientes);

            Console.WriteLine();
        }
    } while (!isValido);
    return cantTareas;
}

void MostrarTareas(List<Tarea> ToDo)
{
    foreach (var item in ToDo)
    {
        System.Console.WriteLine(item.Descripcion);
    }
}

void CrearTareas(List<Tarea> ToDo, int cantTareas)
{
    for (int i = 0; cantTareas < i; i++)
    {
        Tarea miTarea = new Tarea();
        miTarea.Descripcion = "Una descripcion";
        miTarea.Duracion = 5;
        miTarea.TareaID = i;
        ToDo.Add(miTarea);
    }
}

public class Tarea
{
    private int duracion;
            Console.WriteLine("TAREAS REALIZADAS:");
            MostrarTareas(tareasRealizadas);
            break;

        case 0:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción incorrecta.");
            break;
    }

} while (opcion != 0);


int SolicitarCantidadDeTareas()
{
    string cantTareasText;
    int cantTareas;
    bool isValido;

    do
    {
        cantTareasText = Console.ReadLine();

        isValido = int.TryParse(cantTareasText, out cantTareas) && cantTareas > 0;

        if (!isValido)
        {
            Console.WriteLine("Debe ingresar una cantidad válida mayor a 0.");
            Console.Write("Ingrese nuevamente la cantidad de tareas: ");
        }

    } while (!isValido);

    return cantTareas;
}


void CrearTareas(List<Tarea> tareasPendientes, int cantTareas)
{
    Random random = new Random();

    for (int i = 0; i < cantTareas; i++)
    {
        Tarea miTarea = new Tarea();

        miTarea.TareaID = i + 1;
        miTarea.Descripcion = $"Tarea {i + 1}";
        miTarea.Duracion = random.Next(10, 101);

        tareasPendientes.Add(miTarea);
    }
}


void MostrarTareas(List<Tarea> tareas)
{
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas para mostrar.");
        return;
    }

    foreach (Tarea tarea in tareas)
    {
        Console.WriteLine("----------------------");
        Console.WriteLine($"ID: {tarea.TareaID}");
        Console.WriteLine($"Descripción: {tarea.Descripcion}");
        Console.WriteLine($"Duración: {tarea.Duracion} minutos");
    }

    Console.WriteLine("----------------------");
}


void MarcarTareaComoRealizada(List<Tarea> tareasPendientes, List<Tarea> tareasRealizadas)
{
    if (tareasPendientes.Count == 0)
    {
        Console.WriteLine("No hay tareas pendientes para realizar.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("TAREAS PENDIENTES:");
    MostrarTareas(tareasPendientes);

    Console.Write("Ingrese el ID de la tarea que desea marcar como realizada: ");

    int idBuscado;
    bool idValido = int.TryParse(Console.ReadLine(), out idBuscado);

    if (!idValido)
    {
        Console.WriteLine("Debe ingresar un ID válido.");
        return;
    }

    Tarea tareaEncontrada = null;

    foreach (Tarea tarea in tareasPendientes)
    {
        if (tarea.TareaID == idBuscado)
        {
            tareaEncontrada = tarea;
        }
    }

    if (tareaEncontrada != null)
    {
        tareasRealizadas.Add(tareaEncontrada);
        tareasPendientes.Remove(tareaEncontrada);

        Console.WriteLine("La tarea fue marcada como realizada.");
    }
    else
    {
        Console.WriteLine("No se encontró una tarea pendiente con ese ID.");
    }
}


void BuscarTareaPorDescripcion(List<Tarea> tareasPendientes)
{
    if (tareasPendientes.Count == 0)
    {
        Console.WriteLine("No hay tareas pendientes para buscar.");
        return;
    }

    Console.Write("Ingrese una descripción o parte de ella para buscar: ");
    string busqueda = Console.ReadLine();

    bool encontrada = false;

    foreach (Tarea tarea in tareasPendientes)
    {
        if (tarea.Descripcion.ToLower().Contains(busqueda.ToLower()))
        {
            Console.WriteLine("----------------------");
            Console.WriteLine($"ID: {tarea.TareaID}");
            Console.WriteLine($"Descripción: {tarea.Descripcion}");
            Console.WriteLine($"Duración: {tarea.Duracion} minutos");

            encontrada = true;
        }
    }

    if (!encontrada)
    {
        Console.WriteLine("No se encontraron tareas pendientes con esa descripción.");
    }
}

static int menu()
{
    int opcion;
    Console.WriteLine();
    Console.WriteLine("===== MENÚ PRINCIPAL =====");
    Console.WriteLine("1. Mostrar tareas pendientes");
    Console.WriteLine("2. Marcar tarea como realizada");
    Console.WriteLine("3. Buscar tarea pendiente por descripción");
    Console.WriteLine("4. Mostrar todas las tareas");
    Console.WriteLine("0. Salir");
    Console.Write("Ingrese una opción: ");

    bool opcionValida = int.TryParse(Console.ReadLine(), out opcion);

    if (!opcionValida)
    {
        Console.WriteLine("Debe ingresar una opción válida.");
        opcion = -1;
    }

    return opcion;
}

public class Tarea
{
    private int duracion;

    public int TareaID { get; set; }

    public string Descripcion { get; set; }

    public int Duracion
    {
        get => duracion;
        set
        {
            if (IsDuracionValido(value))
            {
                duracion = value;
            }
        }
    }
    public int Duracion
    {
        get => duracion;
        set
        {
            if (IsDuracionValido(value))
            {
                duracion = value;
            }
        }
    }
    private bool IsDuracionValido(int value) => value > 10 && value < 100;
}


    private bool IsDuracionValido(int value)
    {
        return value >= 10 && value <= 100;
    }
}