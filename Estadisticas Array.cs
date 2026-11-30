
using System;

class Program
{
    // Calcular el máximo
    static int CalcularMaximo(int[] numeros)
    {
        if (numeros == null || numeros.Length == 0)
            throw new ArgumentException("El array no puede estar vacío.");

        int maximo = numeros[0];

        foreach (int numero in numeros)
        {
            if (numero > maximo)
                maximo = numero;
        }

        return maximo;
    }

    // Calcular el mínimo
    static int CalcularMinimo(int[] numeros)
    {
        if (numeros == null || numeros.Length == 0)
            throw new ArgumentException("El array no puede estar vacío.");

        int minimo = numeros[0];

        foreach (int numero in numeros)
        {
            if (numero < minimo)
                minimo = numero;
        }

        return minimo;
    }

    // Calcular la media
    static double CalcularMedia(int[] numeros)
    {
        if (numeros == null || numeros.Length == 0)
            throw new ArgumentException("El array no puede estar vacío.");

        double suma = 0;

        foreach (int numero in numeros)
        {
            suma += numero;
        }

        return suma / numeros.Length;
    }

    // Calcular la mediana
    static double CalcularMediana(int[] numeros)
    {
        if (numeros == null || numeros.Length == 0)
            throw new ArgumentException("El array no puede estar vacío.");

        int[] ordenados = (int[])numeros.Clone();
        Array.Sort(ordenados);

        int mitad = ordenados.Length / 2;

        if (ordenados.Length % 2 == 0)
        {
            return ((double)ordenados[mitad - 1] +
                    ordenados[mitad]) / 2;
        }

        return ordenados[mitad];
    }

    static void Main()
    {
        int[] numeros = { 8, 3, 10, 5, 2, 7 };

        int opcion;

        do
        {
            Console.WriteLine("\n=== ESTADÍSTICAS DE ARRAYS ===");
            Console.WriteLine("Array: " + string.Join(", ", numeros));
            Console.WriteLine("1. Calcular máximo");
            Console.WriteLine("2. Calcular mínimo");
            Console.WriteLine("3. Calcular media");
            Console.WriteLine("4. Calcular mediana");
            Console.WriteLine("5. Salir");
            Console.Write("Selecciona una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Introduce un número válido.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Máximo: " + CalcularMaximo(numeros));
                    break;

                case 2:
                    Console.WriteLine("Mínimo: " + CalcularMinimo(numeros));
                    break;

                case 3:
                    Console.WriteLine("Media: " + CalcularMedia(numeros));
                    break;

                case 4:
                    Console.WriteLine("Mediana: " + CalcularMediana(numeros));
                    break;

                case 5:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 5);
    }
}
