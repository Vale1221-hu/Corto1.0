using System;

class Program
{
    //validacion 
    static double PedirNumero(string mensaje)
    {
        double num;
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out num) && num >= 0)
            {
                return num; 
            }
            else
            {
                Console.WriteLine("Dato invalido, intenta otra vez.");
            }
        }
    }

    // calcular promedio
    static double Promedio(double[] datos)
    {
        double suma = 0;
        for (int i = 0; i < datos.Length; i++)
        {
            suma += datos[i];
        }
        return suma / datos.Length;
    }

    //  calcular mediana
    static double Mediana(double[] datos)
    {
        double[] copia = new double[datos.Length];
        datos.CopyTo(copia, 0);

        Array.Sort(copia);

        int n = copia.Length;

        if (n % 2 == 0)
        {
            return (copia[n / 2 - 1] + copia[n / 2]) / 2;
        }
        else
        {
            return copia[n / 2];
        }
    }
    //// calcular media
    //static double media (double[] datos)
    //{
    //    double[] copia = new double[datos.Length];
    //    datos.CopyTo(copia, 0);

    //    Array.Sort(copia);

    //    int n = copia.Length;

    //    if (n % datos == 0)
    //    {
    //        return (copia[n / datos - 1] + copia[n / datos]) / 2;
    //    }
    //    else
    //    {
    //        return copia[n / 2];
    //    }
    //}

    static void Main()
    {
        int cantidad;

        // cantidad de electrodomesticos
        while (true)
        {
            Console.Write("Cuantos electrodomesticos tienes: ");
            if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad > 0)
                break;
            else
                Console.WriteLine("Numero invalido.");
        }

        string[] nombres = new string[cantidad];

        double[] diario = new double[cantidad];
        double[] semanal = new double[cantidad];
        double[] mensual = new double[cantidad];

        // dar los datos
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write("\nNombre del electrodomestico #" + (i + 1) + ": ");
            nombres[i] = Console.ReadLine();

            diario[i] = PedirNumero("Consumo diario: ");
            semanal[i] = PedirNumero("Consumo semanal: ");
            mensual[i] = PedirNumero("Consumo mensual: ");
        }

        // Calcular 
        double promDiario = Promedio(diario);
        double promSemanal = Promedio(semanal);
        double promMensual = Promedio(mensual);

        double medDiario = Mediana(diario);
        double medSemanal = Mediana(semanal);
        double medMensual = Mediana(mensual);

        
        Console.WriteLine("\n- RESULTADOS -");

        Console.WriteLine("\nPromedios:");
        Console.WriteLine("Diario: " + promDiario);
        Console.WriteLine("Semanal: " + promSemanal);
        Console.WriteLine("Mensual: " + promMensual);

        Console.WriteLine("\nMedianas:");
        Console.WriteLine("Diario: " + medDiario);
        Console.WriteLine("Semanal: " + medSemanal);
        Console.WriteLine("Mensual: " + medMensual);

        Console.WriteLine("\nPresiona una tecla para salir...");
        Console.ReadKey();
    }
}

