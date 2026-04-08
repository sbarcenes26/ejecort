using System;

class Program
{
    static string[] nombres = new string[10];
    static double[] notas = new double[10];
    static int cantidad;

    static void Main()
    {
        RegistrarDatos();

        int opcion;
        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Mostrar estudiantes");
            Console.WriteLine("2. Calcular promedio");
            Console.WriteLine("3. Mayor nota");
            Console.WriteLine("4. Menor nota");
            Console.WriteLine("5. Aprobados y reprobados");
            Console.WriteLine("6. Buscar por nombre");
            Console.WriteLine("7. Salir");
            Console.Write("Opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: Mostrar(); break;
                case 2: Promedio(); break;
                case 3: MayorNota(); break;
                case 4: MenorNota(); break;
                case 5: ContarEstados(); break;
                case 6: Buscar(); break;
            }
        } while (opcion != 7);
    }

    static void RegistrarDatos()
    {
        Console.Write("Cantidad de estudiantes (max 10): ");
        cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write("Nombre: ");
            nombres[i] = Console.ReadLine();

            Console.Write("Nota: ");
            notas[i] = double.Parse(Console.ReadLine());
        }
    }

    static void Mostrar()
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(nombres[i] + " - " + notas[i]);
        }
    }

    static void Promedio()
    {
        double suma = 0;
        for (int i = 0; i < cantidad; i++)
        {
            suma += notas[i];
        }
        Console.WriteLine("Promedio: " + (suma / cantidad));
    }

    static void MayorNota()
    {
        double mayor = notas[0];
        string nombre = nombres[0];

        for (int i = 1; i < cantidad; i++)
        {
            if (notas[i] > mayor)
            {
                mayor = notas[i];
                nombre = nombres[i];
            }
        }

        Console.WriteLine("Mayor nota: " + nombre + " - " + mayor);
    }

    static void MenorNota()
    {
        double menor = notas[0];
        string nombre = nombres[0];

        for (int i = 1; i < cantidad; i++)
        {
            if (notas[i] < menor)
            {
                menor = notas[i];
                nombre = nombres[i];
            }
        }

        Console.WriteLine("Menor nota: " + nombre + " - " + menor);
    }

    static void ContarEstados()
    {
        int aprobados = 0, reprobados = 0;

        for (int i = 0; i < cantidad; i++)
        {
            if (notas[i] >= 6)
                aprobados++;
            else
                reprobados++;
        }

        Console.WriteLine("Aprobados: " + aprobados);
        Console.WriteLine("Reprobados: " + reprobados);
    }

    static void Buscar()
    {
        Console.Write("Nombre a buscar: ");
        string buscar = Console.ReadLine();
        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (nombres[i].ToLower() == buscar.ToLower())
            {
                Console.WriteLine("Nota: " + notas[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("No encontrado");
    }
}
