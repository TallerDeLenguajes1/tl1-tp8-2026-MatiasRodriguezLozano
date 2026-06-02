
using System;
using System.Collections.Generic;

static class ToDo
{
    public static void Main()
    {
        List<Tarea> ToDo = new List<Tarea>();
        Console.Write("Ingrese la cantidad de tareas que desea cargar: ");
        string cantTareasText = Console.ReadLine();

        if (!int.TryParse(cantTareasText, out int cantTareas))
        {
            Console.WriteLine("Debe ingresar una cantidad válida.");
            Console.WriteLine();
        }

        for (int i=0; cantTareas<i; i++)
            {
                
            }
    
    }
    
}

class Tarea
{
    public int TareaID { get; set; }
    public string Descripcion { get; set; }
    public int Duracion { get; set; }
}

