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
    private bool IsDuracionValido(int value) => value > 10 && value < 100;
}


