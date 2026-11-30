
using System;

class Program
{
    static void Main()
    {
        int[] numeros = { 8, 3, 5, 1, 9, 2 };
        int opcion;

        do
        {
            Console.WriteLine("\n===== MENU ARRAY OPERACIONES =====");
            Console.WriteLine("1. Ordenar array");
            Console.WriteLine("2. Calcular desviacion tipica");
            Console.WriteLine("3. Binarizar array");
            Console.WriteLine("4. Mostrar array");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opcion incorrecta");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Array.Sort(numeros);
                    Console.WriteLine("Array ordenado:");
                    MostrarArray(numeros);
                    break;

                case 2:
                    if (numeros.Length == 0)
                    {
                        Console.WriteLine("El array esta vacio");
                    }
                    else
                    {
                        double media = 0;

                        for (int i = 0; i < numeros.Length; i++)
                            media += numeros[i];

                        media /= numeros.Length;

                        double suma = 0;

                        for (int i = 0; i < numeros.Length; i++)
                        {
                            suma += (numeros[i] - media) *
                                    (numeros[i] - media);
                        }

                        double desviacion = Math.Sqrt(suma / numeros.Length);

                        Console.WriteLine("Desviacion tipica: " + desviacion);
                    }
                    break;

                case 3:
                    Console.Write("Introduce el numero n: ");

                    if (int.TryParse(Console.ReadLine(), out int n))
                    {
                        int[] binario = new int[numeros.Length];

                        for (int i = 0; i < numeros.Length; i++)
                        {
                            if (numeros[i] < n)
                                binario[i] = 0;
                            else
                                binario[i] = 1;
                        }

                        Console.WriteLine("Array binarizado:");
                        MostrarArray(binario);
                    }
                    else
                    {
                        Console.WriteLine("Numero incorrecto");
                    }
                    break;

                case 4:
                    Console.WriteLine("Array actual:");
                    MostrarArray(numeros);
                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

        } while (opcion != 0);
    }

    static void MostrarArray(int[] array)
    {
        Console.Write("[ ");

        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);

            if (i < array.Length - 1)
                Console.Write(", ");
        }

        Console.WriteLine(" ]");
    }
}
