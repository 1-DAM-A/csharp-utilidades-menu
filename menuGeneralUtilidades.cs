using System;
using System.Linq;
using System.Text;

namespace csharp_utilidades_menu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("\n=========================================");
                Console.WriteLine("       MENÚ GENERAL DE UTILIDADES        ");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Array");
                Console.WriteLine("2. Número");
                Console.WriteLine("3. String");
                Console.WriteLine("4. Decimales");
                Console.WriteLine("0. Salir");
                Console.Write("Elige una categoría: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción no válida. Introduce un número.");
                    opcion = -1;
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        MenuArray();
                        break;
                    case 2:
                        MenuNumero();
                        break;
                    case 3:
                        MenuString();
                        break;
                    case 4:
                        MenuDecimales();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción fuera de rango.");
                        break;
                }
            } while (opcion != 0);
        }

        // =========================================================
        // 1. SUBMENÚ ARRAY (Operaciones + Estadísticas)
        // =========================================================
        static void MenuArray()
        {
            int[] numeros = PedirArrayPorTeclado();
            int opcion;

            do
            {
                Console.WriteLine("\n--- UTILIDADES DE ARRAY ---");
                Console.WriteLine("Array actual: [ " + string.Join(", ", numeros) + " ]");
                Console.WriteLine("1. Ordenar array");
                Console.WriteLine("2. Calcular desviación típica");
                Console.WriteLine("3. Binarizar array");
                Console.WriteLine("4. Calcular máximo");
                Console.WriteLine("5. Calcular mínimo");
                Console.WriteLine("6. Calcular media");
                Console.WriteLine("7. Calcular mediana");
                Console.WriteLine("8. Introducir un nuevo array");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción incorrecta.");
                    opcion = -1;
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Array.Sort(numeros);
                        Console.WriteLine("Array ordenado: [ " + string.Join(", ", numeros) + " ]");
                        break;
                    case 2:
                        Console.WriteLine($"Desviación típica: {UtilidadesArray.CalcularDesviacionTipica(numeros):F4}");
                        break;
                    case 3:
                        Console.Write("Introduce el número umbral n: ");
                        if (int.TryParse(Console.ReadLine(), out int n))
                        {
                            int[] binario = UtilidadesArray.BinarizarArray(numeros, n);
                            Console.WriteLine("Array binarizado: [ " + string.Join(", ", binario) + " ]");
                        }
                        else
                        {
                            Console.WriteLine("Número incorrecto.");
                        }
                        break;
                    case 4:
                        Console.WriteLine($"Máximo: {UtilidadesArray.CalcularMaximo(numeros)}");
                        break;
                    case 5:
                        Console.WriteLine($"Mínimo: {UtilidadesArray.CalcularMinimo(numeros)}");
                        break;
                    case 6:
                        Console.WriteLine($"Media: {UtilidadesArray.CalcularMedia(numeros):F2}");
                        break;
                    case 7:
                        Console.WriteLine($"Mediana: {UtilidadesArray.CalcularMediana(numeros):F2}");
                        break;
                    case 8:
                        numeros = PedirArrayPorTeclado();
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            } while (opcion != 0);
        }

        static int[] PedirArrayPorTeclado()
        {
            int cantidad;
            do
            {
                Console.Write("\n¿Cuántos números enteros tendrá el array? (mínimo 1): ");
            } while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 1);

            int[] array = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                int valor;
                do
                {
                    Console.Write($"Introduce el elemento {i + 1}: ");
                } while (!int.TryParse(Console.ReadLine(), out valor));
                array[i] = valor;
            }
            return array;
        }

        // =========================================================
        // 2. SUBMENÚ NÚMERO (Tiempo, Primo, Factorial, Pell, Armstrong, Dígitos)
        // =========================================================
        static void MenuNumero()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- UTILIDADES DE NÚMERO ---");
                Console.WriteLine("1. Convertir segundos a horas, minutos y segundos");
                Console.WriteLine("2. Comprobar si un número es primo");
                Console.WriteLine("3. Calcular factorial de un número");
                Console.WriteLine("4. Mostrar los primeros 15 números de la serie de Pell");
                Console.WriteLine("5. Comprobar si un número es de Armstrong");
                Console.WriteLine("6. Comprobar si todos los dígitos son diferentes");
                Console.WriteLine("0. Volver al menú principal");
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
                        Console.Write("Escribe un número de segundos: ");
                        if (int.TryParse(Console.ReadLine(), out int totalSegundos) && totalSegundos >= 0)
                            Console.WriteLine(UtilidadesNumero.ConvertirSegundos(totalSegundos));
                        else
                            Console.WriteLine("Introduce un número entero positivo.");
                        break;

                    case 2:
                        Console.Write("Escribe un número entero: ");
                        if (int.TryParse(Console.ReadLine(), out int numPrimo))
                            Console.WriteLine(UtilidadesNumero.EsPrimo(numPrimo)
                                ? $"El número {numPrimo} es primo."
                                : $"El número {numPrimo} NO es primo.");
                        else
                            Console.WriteLine("Número no válido.");
                        break;

                    case 3:
                        Console.Write("Escribe un número para calcular su factorial (0 a 20): ");
                        if (int.TryParse(Console.ReadLine(), out int numFact) && numFact >= 0 && numFact <= 20)
                            Console.WriteLine($"El factorial de {numFact} es {UtilidadesNumero.CalcularFactorial(numFact)}");
                        else
                            Console.WriteLine("Introduce un entero entre 0 y 20.");
                        break;

                    case 4:
                        Console.WriteLine("Los primeros 15 números de la serie de Pell son:");
                        UtilidadesNumero.MostrarSeriePell(15);
                        break;

                    case 5:
                        Console.Write("Escribe un número entero positivo: ");
                        if (int.TryParse(Console.ReadLine(), out int numArmstrong) && numArmstrong >= 0)
                            Console.WriteLine(UtilidadesNumero.EsArmstrong(numArmstrong)
                                ? $"El número {numArmstrong} es de Armstrong."
                                : $"El número {numArmstrong} NO es de Armstrong.");
                        else
                            Console.WriteLine("Número no válido.");
                        break;

                    case 6:
                        Console.Write("Escribe un número entero positivo: ");
                        if (int.TryParse(Console.ReadLine(), out int numDigitos) && numDigitos >= 0)
                            Console.WriteLine(UtilidadesNumero.TieneDigitosDiferentes(numDigitos)
                                ? $"El número {numDigitos} tiene todos sus dígitos diferentes."
                                : $"El número {numDigitos} tiene dígitos repetidos.");
                        else
                            Console.WriteLine("Número no válido.");
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opción fuera de rango.");
                        break;
                }
            } while (opcion != 0);
        }

        // =========================================================
        // 3. SUBMENÚ STRING (Transformación + Palíndromos)
        // =========================================================
        static void MenuString()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- UTILIDADES DE STRING ---");
                Console.WriteLine("1. Repetir dos textos concatenados N veces");
                Console.WriteLine("2. Duplicar cada letra de un texto (ej. NBA -> NNBBAA)");
                Console.WriteLine("3. Borrar apariciones de un subtexto dentro de un texto");
                Console.WriteLine("4. Comprobar si un texto es palíndromo");
                Console.WriteLine("5. Mostrar texto en mayúsculas y minúsculas");
                Console.WriteLine("6. Contar ocurrencias de una letra en un texto");
                Console.WriteLine("0. Volver al menú principal");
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
                        Console.Write("Introduce el primer texto: ");
                        string s1 = Console.ReadLine() ?? "";
                        Console.Write("Introduce el segundo texto: ");
                        string s2 = Console.ReadLine() ?? "";
                        Console.Write("¿Cuántas veces quieres repetirlos?: ");
                        if (int.TryParse(Console.ReadLine(), out int veces))
                            Console.WriteLine($"Resultado: {UtilidadesString.RepetirDosStrings(s1, s2, veces)}");
                        else
                            Console.WriteLine("Cantidad no válida.");
                        break;

                    case 2:
                        Console.Write("Introduce el texto: ");
                        string textoDup = Console.ReadLine() ?? "";
                        Console.WriteLine($"Resultado: {UtilidadesString.RepetirCadaLetra(textoDup)}");
                        break;

                    case 3:
                        Console.Write("Introduce el texto principal: ");
                        string principal = Console.ReadLine() ?? "";
                        Console.Write("Introduce el texto a borrar: ");
                        string aBorrar = Console.ReadLine() ?? "";
                        Console.WriteLine($"Resultado: {UtilidadesString.BorrarApariciones(principal, aBorrar)}");
                        break;

                    case 4:
                        Console.Write("Introduce la palabra o frase: ");
                        string posiblePal = Console.ReadLine() ?? "";
                        Console.WriteLine($"¿Es palíndromo?: {UtilidadesString.EsPalindromo(posiblePal)}");
                        break;

                    case 5:
                        Console.Write("Introduce un texto o nombre: ");
                        string textoMayMin = Console.ReadLine() ?? "";
                        Console.WriteLine($"Mayúsculas: {textoMayMin.ToUpper()}");
                        Console.WriteLine($"Minúsculas: {textoMayMin.ToLower()}");
                        break;

                    case 6:
                        Console.Write("Introduce el texto: ");
                        string textoContar = Console.ReadLine() ?? "";
                        Console.Write("Introduce la letra a buscar: ");
                        string entradaLetra = Console.ReadLine() ?? "";
                        if (entradaLetra.Length > 0)
                        {
                            char letra = entradaLetra[0];
                            int total = UtilidadesString.ContarOcurrencias(textoContar, letra);
                            Console.WriteLine($"La letra '{letra}' aparece {total} veces.");
                        }
                        else
                        {
                            Console.WriteLine("Debes introducir al menos un carácter.");
                        }
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opción fuera de rango.");
                        break;
                }
            } while (opcion != 0);
        }

        // =========================================================
        // 4. SUBMENÚ DECIMALES
        // =========================================================
        static void MenuDecimales()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n--- UTILIDADES DE DECIMALES ---");
                Console.WriteLine("1. Redondear número al alza");
                Console.WriteLine("2. Eliminar decimales de un número");
                Console.WriteLine("3. Resolver ecuación de segundo grado (ax^2 + bx + c = 0)");
                Console.WriteLine("0. Volver al menú principal");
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
                        Console.Write("Introduce un número decimal: ");
                        if (double.TryParse(Console.ReadLine(), out double numAlza))
                            Console.WriteLine($"Resultado al alza: {Decimales.RedondearAlAlza(numAlza)}");
                        else
                            Console.WriteLine("Número no válido.");
                        break;

                    case 2:
                        Console.Write("Introduce un número decimal: ");
                        if (double.TryParse(Console.ReadLine(), out double numTruncar))
                            Console.WriteLine($"Sin decimales: {Decimales.EliminarDecimales(numTruncar)}");
                        else
                            Console.WriteLine("Número no válido.");
                        break;

                    case 3:
                        Console.Write("Introduce el coeficiente a: ");
                        bool okA = double.TryParse(Console.ReadLine(), out double a);
                        Console.Write("Introduce el coeficiente b: ");
                        bool okB = double.TryParse(Console.ReadLine(), out double b);
                        Console.Write("Introduce el coeficiente c: ");
                        bool okC = double.TryParse(Console.ReadLine(), out double c);

                        if (okA && okB && okC)
                            Console.WriteLine(Decimales.ResolverEcuacionSegundoGrado(a, b, c));
                        else
                            Console.WriteLine("Alguno de los coeficientes no es válido.");
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opción fuera de rango.");
                        break;
                }
            } while (opcion != 0);
        }
    }

    // =========================================================
    // CLASES DE UTILIDADES
    // =========================================================

    public static class UtilidadesArray
    {
        public static double CalcularDesviacionTipica(int[] numeros)
        {
            double media = CalcularMedia(numeros);
            double suma = 0;
            for (int i = 0; i < numeros.Length; i++)
                suma += (numeros[i] - media) * (numeros[i] - media);

            return Math.Sqrt(suma / numeros.Length);
        }

        public static int[] BinarizarArray(int[] numeros, int n)
        {
            int[] binario = new int[numeros.Length];
            for (int i = 0; i < numeros.Length; i++)
                binario[i] = numeros[i] < n ? 0 : 1;

            return binario;
        }

        public static int CalcularMaximo(int[] numeros)
        {
            int maximo = numeros[0];
            foreach (int numero in numeros)
                if (numero > maximo) maximo = numero;
            return maximo;
        }

        public static int CalcularMinimo(int[] numeros)
        {
            int minimo = numeros[0];
            foreach (int numero in numeros)
                if (numero < minimo) minimo = numero;
            return minimo;
        }

        public static double CalcularMedia(int[] numeros)
        {
            double suma = 0;
            foreach (int numero in numeros)
                suma += numero;
            return suma / numeros.Length;
        }

        public static double CalcularMediana(int[] numeros)
        {
            int[] ordenados = (int[])numeros.Clone();
            Array.Sort(ordenados);
            int mitad = ordenados.Length / 2;

            if (ordenados.Length % 2 == 0)
                return ((double)ordenados[mitad - 1] + ordenados[mitad]) / 2;

            return ordenados[mitad];
        }
    }

    public static class UtilidadesNumero
    {
        public static string ConvertirSegundos(int totalSegundos)
        {
            int horas = totalSegundos / 3600;
            int resto = totalSegundos % 3600;
            int minutos = resto / 60;
            int segundos = resto % 60;
            return $"{totalSegundos} segundos son {horas} hora(s), {minutos} minuto(s) y {segundos} segundo(s)";
        }

        public static bool EsPrimo(int numero)
        {
            if (numero < 2) return false;
            for (int i = 2; i < numero; i++)
            {
                if (numero % i == 0) return false;
            }
            return true;
        }

        public static long CalcularFactorial(int n)
        {
            long factorial = 1;
            for (int i = 1; i <= n; i++)
                factorial *= i;
            return factorial;
        }

        public static void MostrarSeriePell(int cantidad)
        {
            int anteriorDelAnterior = 0;
            int anterior = 1;
            Console.WriteLine(anteriorDelAnterior);
            Console.WriteLine(anterior);

            for (int i = 3; i <= cantidad; i++)
            {
                int actual = 2 * anterior + anteriorDelAnterior;
                Console.WriteLine(actual);
                anteriorDelAnterior = anterior;
                anterior = actual;
            }
        }

        public static bool EsArmstrong(int numero)
        {
            if (numero == 0) return true;
            int copia = numero;
            int cantidadDigitos = 0;

            while (copia > 0)
            {
                copia /= 10;
                cantidadDigitos++;
            }

            copia = numero;
            int suma = 0;

            while (copia > 0)
            {
                int digito = copia % 10;
                suma += (int)Math.Pow(digito, cantidadDigitos);
                copia /= 10;
            }

            return suma == numero;
        }

        public static bool TieneDigitosDiferentes(int numero)
        {
            bool[] yaSalio = new bool[10];
            int copia = numero;

            while (copia > 0)
            {
                int digito = copia % 10;
                if (yaSalio[digito]) return false;
                yaSalio[digito] = true;
                copia /= 10;
            }
            return true;
        }
    }

    public static class UtilidadesString
    {
        public static string RepetirDosStrings(string s1, string s2, int veces)
        {
            if (veces <= 0) return string.Empty;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < veces; i++)
            {
                sb.Append(s1);
                sb.Append(s2);
            }
            return sb.ToString();
        }

        public static string RepetirCadaLetra(string texto)
        {
            StringBuilder sb = new StringBuilder(texto.Length * 2);
            foreach (char c in texto)
            {
                sb.Append(c);
                sb.Append(c);
            }
            return sb.ToString();
        }

        public static string BorrarApariciones(string textoPrincipal, string subcadenaABorrar)
        {
            if (string.IsNullOrEmpty(subcadenaABorrar)) return textoPrincipal;
            return textoPrincipal.Replace(subcadenaABorrar, string.Empty);
        }

        public static bool EsPalindromo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;
            string limpio = texto.Replace(" ", "").ToLower();
            string invertido = new string(limpio.Reverse().ToArray());
            return limpio == invertido;
        }

        public static int ContarOcurrencias(string texto, char letra)
        {
            int contador = 0;
            char letraBuscada = char.ToLower(letra);
            foreach (char c in texto.ToLower())
            {
                if (c == letraBuscada) contador++;
            }
            return contador;
        }
    }

    public static class Decimales
    {
        public static double RedondearAlAlza(double numero)
        {
            return Math.Ceiling(numero);
        }

        public static double EliminarDecimales(double numero)
        {
            return Math.Truncate(numero);
        }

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