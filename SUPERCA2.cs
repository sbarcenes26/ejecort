using System;

class Program
{
    static string[] nombres = new string[20];
    static int[] ids = new int[20];
    static string[] tipos = new string[20];
    static int[] cantidades = new int[20];
    static double[] precios = new double[20];
    static string[] vencimientos = new string[20];
    static int cantidad;

    static void Main()
    {
        Registrar();

        int opcion;
        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Mostrar productos");
            Console.WriteLine("2. Promedio de precios");
            Console.WriteLine("3. Producto mas caro");
            Console.WriteLine("4. Producto mas barato");
            Console.WriteLine("5. Mostrar proximos a vencer");
            Console.WriteLine("6. Buscar por nombre, ID o categoria");
            Console.WriteLine("7. Salir");
            Console.Write("Opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: Mostrar(); break;
                case 2: Promedio(); break;
                case 3: MasCaro(); break;
                case 4: MasBarato(); break;
                case 5: ProximosVencer(); break;
                case 6: Buscar(); break;
            }
        } while (opcion != 7);
    }

    static void Registrar()
    {
        Console.Write("Cantidad de productos (max 20): ");
        cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("\nProducto " + (i + 1));
            Console.Write("Nombre: ");
            nombres[i] = Console.ReadLine();
            Console.Write("ID: ");
            ids[i] = int.Parse(Console.ReadLine());
            Console.Write("Tipo: ");
            tipos[i] = Console.ReadLine();
            Console.Write("Cantidad: ");
            cantidades[i] = int.Parse(Console.ReadLine());
            Console.Write("Precio: ");
            precios[i] = double.Parse(Console.ReadLine());
            Console.Write("Fecha vencimiento: ");
            vencimientos[i] = Console.ReadLine();
        }
    }

    static void Mostrar()
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(nombres[i] + " | " + ids[i] + " | " + tipos[i] + " | " + cantidades[i] + " | $" + precios[i] + " | " + vencimientos[i]);
        }
    }

    static void Promedio()
    {
        double suma = 0;
        for (int i = 0; i < cantidad; i++)
            suma += precios[i];

        Console.WriteLine("Promedio: " + (suma / cantidad));
    }

    static void MasCaro()
    {
        double mayor = precios[0];
        string nombre = nombres[0];

        for (int i = 1; i < cantidad; i++)
        {
            if (precios[i] > mayor)
            {
                mayor = precios[i];
                nombre = nombres[i];
            }
        }

        Console.WriteLine("Mas caro: " + nombre + " - $" + mayor);
    }

    static void MasBarato()
    {
        double menor = precios[0];
        string nombre = nombres[0];

        for (int i = 1; i < cantidad; i++)
        {
            if (precios[i] < menor)
            {
                menor = precios[i];
                nombre = nombres[i];
            }
        }

        Console.WriteLine("Mas barato: " + nombre + " - $" + menor);
    }

    static void ProximosVencer()
    {
        Console.WriteLine("Productos y fecha de vencimiento:");
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(nombres[i] + " - " + vencimientos[i]);
        }
    }

    static void Buscar()
    {
        Console.Write("Ingrese nombre, ID o tipo: ");
        string dato = Console.ReadLine().ToLower();
        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (nombres[i].ToLower() == dato || ids[i].ToString() == dato || tipos[i].ToLower() == dato)
            {
                Console.WriteLine(nombres[i] + " | " + ids[i] + " | " + tipos[i] + " | " + cantidades[i] + " | $" + precios[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("Producto no encontrado");
    }
}
