Calculadora calculadora = new Calculadora();

int opcion;

do
{
    Console.WriteLine();
    Console.WriteLine("===== CALCULADORA CON HISTORIAL =====");
    Console.WriteLine($"Resultado actual: {calculadora.Resultado}");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Limpiar resultado");
    Console.WriteLine("6. Mostrar historial");
    Console.WriteLine("0. Salir");
    Console.Write("Ingrese una opción: ");

    bool opcionValida = int.TryParse(Console.ReadLine(), out opcion);

    if (!opcionValida)
    {
        Console.WriteLine("Debe ingresar una opción válida.");
        opcion = -1;
    }

    switch (opcion)
    {
        case 1:
            double valorSuma = SolicitarNumero("Ingrese el valor a sumar: ");
            calculadora.Sumar(valorSuma);
            break;

        case 2:
            double valorResta = SolicitarNumero("Ingrese el valor a restar: ");
            calculadora.Restar(valorResta);
            break;

        case 3:
            double valorMultiplicacion = SolicitarNumero("Ingrese el valor a multiplicar: ");
            calculadora.Multiplicar(valorMultiplicacion);
            break;

        case 4:
            double valorDivision = SolicitarNumero("Ingrese el valor a dividir: ");

            if (valorDivision != 0)
            {
                calculadora.Dividir(valorDivision);
            }
            else
            {
                Console.WriteLine("No se puede dividir por cero.");
            }

            break;

        case 5:
            calculadora.Limpiar();
            Console.WriteLine("Resultado limpiado.");
            break;

        case 6:
            calculadora.MostrarHistorial();
            break;

        case 0:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción incorrecta.");
            break;
    }

} while (opcion != 0);


double SolicitarNumero(string mensaje)
{
    string numeroTexto;
    double numero;
    bool esValido;

    do
    {
        Console.Write(mensaje);
        numeroTexto = Console.ReadLine();

        esValido = double.TryParse(numeroTexto, out numero);

        if (!esValido)
        {
            Console.WriteLine("Debe ingresar un número válido.");
        }

    } while (!esValido);

    return numero;
}


public enum TipoOperacion
{
    Suma,
    Resta,
    Multiplicacion,
    Division,
    Limpiar
}


public class Operacion
{
    private double resultadoAnterior;
    private double nuevoValor;
    private TipoOperacion operacion;

    public double NuevoValor
    {
        get => nuevoValor;
    }

    public TipoOperacion Tipo
    {
        get => operacion;
    }

    public double ResultadoAnterior
    {
        get => resultadoAnterior;
    }

    public double Resultado
    {
        get
        {
            switch (operacion)
            {
                case TipoOperacion.Suma:
                    return resultadoAnterior + nuevoValor;

                case TipoOperacion.Resta:
                    return resultadoAnterior - nuevoValor;

                case TipoOperacion.Multiplicacion:
                    return resultadoAnterior * nuevoValor;

                case TipoOperacion.Division:
                    return resultadoAnterior / nuevoValor;

                case TipoOperacion.Limpiar:
                    return 0;

                default:
                    return resultadoAnterior;
            }
        }
    }

    public Operacion(double resultadoAnterior, double nuevoValor, TipoOperacion operacion)
    {
        this.resultadoAnterior = resultadoAnterior;
        this.nuevoValor = nuevoValor;
        this.operacion = operacion;
    }

    public void MostrarOperacion()
    {
        switch (operacion)
        {
            case TipoOperacion.Suma:
                Console.WriteLine($"{resultadoAnterior} + {nuevoValor} = {Resultado}");
                break;

            case TipoOperacion.Resta:
                Console.WriteLine($"{resultadoAnterior} - {nuevoValor} = {Resultado}");
                break;

            case TipoOperacion.Multiplicacion:
                Console.WriteLine($"{resultadoAnterior} * {nuevoValor} = {Resultado}");
                break;

            case TipoOperacion.Division:
                Console.WriteLine($"{resultadoAnterior} / {nuevoValor} = {Resultado}");
                break;

            case TipoOperacion.Limpiar:
                Console.WriteLine($"Limpiar: {resultadoAnterior} pasa a 0");
                break;
        }
    }
}


public class Calculadora
{
    private double resultado;
    private List<Operacion> historial;

    public double Resultado
    {
        get => resultado;
    }

    public Calculadora()
    {
        resultado = 0;
        historial = new List<Operacion>();
    }

    public void Sumar(double valor)
    {
        Operacion operacion = new Operacion(resultado, valor, TipoOperacion.Suma);

        historial.Add(operacion);
        resultado = operacion.Resultado;
    }

    public void Restar(double valor)
    {
        Operacion operacion = new Operacion(resultado, valor, TipoOperacion.Resta);

        historial.Add(operacion);
        resultado = operacion.Resultado;
    }

    public void Multiplicar(double valor)
    {
        Operacion operacion = new Operacion(resultado, valor, TipoOperacion.Multiplicacion);

        historial.Add(operacion);
        resultado = operacion.Resultado;
    }

    public void Dividir(double valor)
    {
        Operacion operacion = new Operacion(resultado, valor, TipoOperacion.Division);

        historial.Add(operacion);
        resultado = operacion.Resultado;
    }

    public void Limpiar()
    {
        Operacion operacion = new Operacion(resultado, 0, TipoOperacion.Limpiar);

        historial.Add(operacion);
        resultado = operacion.Resultado;
    }

    public void MostrarHistorial()
    {
        if (historial.Count == 0)
        {
            Console.WriteLine("No hay operaciones en el historial.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("===== HISTORIAL =====");

        foreach (Operacion operacion in historial)
        {
            operacion.MostrarOperacion();
        }
    }
}