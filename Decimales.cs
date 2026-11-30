using System;

namespace csharp_utilidades_menu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- UTILIDADES DE DECIMALES ---");
                Console.WriteLine("1. Redondear número al alza");
                Console.WriteLine("2. Eliminar decimales de un número");
                Console.WriteLine("3. Resolver ecuación de segundo grado (ax^2 + bx + c = 0)");
                Console.WriteLine("0. Salir");
                Console.Write("Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción no válida.");
                    opcion = -1;
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Introduce un número decimal (ej. 4.2): ");
                        double numAlza = double.Parse(Console.ReadLine() ?? "0");
                        Console.WriteLine($"Resultado al alza: {Decimales.RedondearAlAlza(numAlza)}");
                        break;

                    case 2:
                        Console.Write("Introduce un número decimal (ej. 7.89): ");
                        double numTruncar = double.Parse(Console.ReadLine() ?? "0");
                        Console.WriteLine($"Sin decimales: {Decimales.EliminarDecimales(numTruncar)}");
                        break;

                    case 3:
                        Console.Write("Introduce el coeficiente a: ");
                        double a = double.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Introduce el coeficiente b: ");
                        double b = double.Parse(Console.ReadLine() ?? "0");
                        Console.Write("Introduce el coeficiente c: ");
                        double c = double.Parse(Console.ReadLine() ?? "0");
                        Console.WriteLine(Decimales.ResolverEcuacionSegundoGrado(a, b, c));
                        break;

                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción fuera de rango.");
                        break;
                }

            } while (opcion != 0);
        }
    }

    public static class Decimales
    {
        // 1. Redondear el número al alza
        public static double RedondearAlAlza(double numero)
        {
            return Math.Ceiling(numero);
        }

        // 2. Eliminar los decimales del número (truncar)
        public static double EliminarDecimales(double numero)
        {
            return Math.Truncate(numero);
        }

        // 3. Resolver ecuación de segundo grado: ax^2 + bx + c = 0
        public static string ResolverEcuacionSegundoGrado(double a, double b, double c)
        {
            if (a == 0)
            {
                if (b == 0)
                    return "No es una ecuación válida (a = 0 y b = 0).";

                double x = -c / b;
                return $"Es una ecuación de primer grado. Solución única: x = {x:F2}";
            }

            double discriminante = (b * b) - (4 * a * c);

            if (discriminante > 0)
            {
                double x1 = (-b + Math.Sqrt(discriminante)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminante)) / (2 * a);
                return $"Dos soluciones reales: x1 = {x1:F2}, x2 = {x2:F2}";
            }
            else if (discriminante == 0)
            {
                double x = -b / (2 * a);
                return $"Una solución real doble: x = {x:F2}";
            }
            else
            {
                return "La ecuación no tiene soluciones reales (discriminante negativo).";
            }
        }
    }
}