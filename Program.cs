using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int opcionGeneral;

        do
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("        LABORATORIO 11 - ARREGLOS         ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Detección de palíndromos");
            Console.WriteLine("2. Traducción de palabras");
            Console.WriteLine("3. Calificación de un curso");
            Console.WriteLine("4. Simulación de pagos de planilla");
            Console.WriteLine("5. Salir");


            opcionGeneral = LeerEntero("Seleccione una opción: ", 1, 5);
            Console.Clear();

            switch (opcionGeneral)
            {
                case 1:
                    Ejercicio1_Palindromos();
                    break;

                case 2:
                    Ejercicio2_Traduccion();
                    break;

                case 3:
                    Ejercicio3_Calificaciones();
                    break;

                case 4:
                    Ejercicio4_Planilla();
                    break;

                case 5:
                    Console.WriteLine("Programa finalizado.");
                    break;
            }

        } while (opcionGeneral != 5);
    }
    // EJERCICIO 1 : PALINDROMOS
    static void Ejercicio1_Palindromos()
    {
        Console.WriteLine("=EJERCICIO 1=");

        string palabra;

        do
        {
            Console.Write("Ingresa una palabra: ");
            palabra = Console.ReadLine().Trim();
        }
        while (palabra == "");

        string palabraMinuscula = palabra.ToLower();
        char[] letras = palabraMinuscula.ToCharArray();

        bool esPalindromo = true;

        for (int i = 0; i < letras.Length / 2; i++)
        {
            if (letras[i] != letras[letras.Length - 1 - i])
            {
                esPalindromo = false;
                break;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Palabra ingresada: " + palabra);
        Console.WriteLine("Es palíndromo?: " + esPalindromo);

        Pausa();
    }
    // EJERCICIO 2
    static void Ejercicio2_Traduccion()
    {
        string[] espanol = { "rojo", "azul", "amarillo", "blanco", "verde" };
        string[] ingles = { "red", "blue", "yellow", "white", "green" };
        string[] italiano = { "rosso", "blu", "giallo", "bianco", "verde" };

        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("==EJERCICIO 2==");
            Console.WriteLine("1. Practicar lección");
            Console.WriteLine("2. Terminar lección");

            opcion = LeerEntero("Seleccione una opción: ", 1, 2);
            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese una palabra en español: ");
                    string entrada = Console.ReadLine().Trim().ToLower();

                    int indice = -1;

                    for (int i = 0; i < espanol.Length; i++)
                    {
                        if (entrada == espanol[i])
                        {
                            indice = i;
                            break;
                        }
                    }

                    if (indice == -1)
                    {
                        Console.WriteLine("La palabra no corresponde a la lección actual.");
                    }
                    else
                    {
                        Console.WriteLine(
                            Capitalizar(espanol[indice]) + ", " +
                            Capitalizar(ingles[indice]) + ", " +
                            Capitalizar(italiano[indice])
                        );
                    }

                    Pausa();
                    break;

                case 2:
                    Console.WriteLine("Fin de la leccion");
                    Pausa();
                    break;
            }

        } while (opcion != 2);
    }
    // EJERCICIO 3
    static void Ejercicio3_Calificaciones()
    {
        int[] calificaciones = new int[10];
        Random aleatorio = new Random();

        for (int i = 0; i < calificaciones.Length; i++)
        {
            calificaciones[i] = aleatorio.Next(50, 101);
        }

        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===EJERCICIO 3: CALIFICACIÓN DE UN CURSO===");
            Console.WriteLine("1. Rendimiento");
            Console.WriteLine("2. Estadísticas");
            Console.WriteLine("3. Salir");

            opcion = LeerEntero("Seleccione una opción: ", 1, 3);
            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Calificaciones:");
                    for (int i = 0; i < calificaciones.Length; i++)
                    {
                        if (calificaciones[i] >= 50 && calificaciones[i] <= 64)
                        {
                            Console.ForegroundColor = ConsoleColor.Magenta;
                        }
                        else if (calificaciones[i] >= 65 && calificaciones[i] <= 79)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                        }

                        Console.Write(calificaciones[i] + "  ");
                    }

                    Console.ResetColor();
                    Console.WriteLine();
                    Pausa();
                    break;

                case 2:
                    int mayor = calificaciones[0];
                    int menor = calificaciones[0];
                    int suma = 0;

                    for (int i = 0; i < calificaciones.Length; i++)
                    {
                        suma += calificaciones[i];

                        if (calificaciones[i] > mayor)
                        {
                            mayor = calificaciones[i];
                        }

                        if (calificaciones[i] < menor)
                        {
                            menor = calificaciones[i];
                        }
                    }

                    double promedio = (double)suma / calificaciones.Length;

                    Console.WriteLine("Promedio: " + promedio.ToString("0.00"));
                    Console.WriteLine("Calificación más alta: " + mayor);
                    Console.WriteLine("Calificación más baja: " + menor);

                    Pausa();
                    break;

                case 3:
                    Console.WriteLine("Fin del ejercicio 3");
                    Pausa();
                    break;
            }

        } while (opcion != 3);
    }

    //EJERCICO 4
    static void Ejercicio4_Planilla()
    {
        Console.WriteLine("=====EJERCICIO 4=====");

        string[] nombres = { "Ana", "Mario", "Saúl", "Karla", "María", "José" };
        double[] salario_x_hora = { 100.00, 125.50, 98.65, 125.00, 132.50, 102.50 };
        double[] horas_laboradas = new double[6];

        Console.WriteLine();
        Console.WriteLine("Ingrese las horas totales de trabajo por cada empleado:");
        Console.WriteLine();

        for (int i = 0; i < nombres.Length; i++)
        {
            horas_laboradas[i] = LeerDouble("Horas trabajadas por " + nombres[i] + ": ", 0);
        }

        Console.WriteLine();
        Console.WriteLine("===== PAGOS SEMANALES =====");

        for (int i = 0; i < nombres.Length; i++)
        {
            double pagoTotal;

            if (horas_laboradas[i] <= 40)
            {
                pagoTotal = horas_laboradas[i] * salario_x_hora[i];
            }
            else
            {
                double horasOrdinarias = 40;
                double horasExtra = horas_laboradas[i] - 40;

                pagoTotal = (horasOrdinarias * salario_x_hora[i]) +
                            (horasExtra * salario_x_hora[i] * 1.5);
            }

            Console.WriteLine(nombres[i] + ": Q" + pagoTotal.ToString("0.00"));
        }

        Pausa();
    }

//FUNCIONES
    static int LeerEntero(string mensaje, int minimo, int maximo)
    {
        int valor;
        bool valido;

        do
        {
            Console.Write(mensaje);
            valido = int.TryParse(Console.ReadLine(), out valor);

            if (!valido || valor < minimo || valor > maximo)
            {
                Console.WriteLine("Ingrese una opción válida.");
            }

        } while (!valido || valor < minimo || valor > maximo);

        return valor;
    }

    static double LeerDouble(string mensaje, double minimo)
    {
        double valor;
        bool valido;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine().Trim();

            valido = double.TryParse(entrada, out valor);

            if (!valido || valor < minimo)
            {
                Console.WriteLine("Ingrese un valor numérico válido.");
            }

        } while (!valido || valor < minimo);

        return valor;
    }

    static string Capitalizar(string texto)
    {
        if (texto.Length == 0)
        {
            return texto;
        }

        return texto.Substring(0, 1).ToUpper() + texto.Substring(1).ToLower();
    }

    static void Pausa()
    {
        Console.WriteLine();
        Console.WriteLine("Presiona Enter para seguir...");
        Console.ReadLine();
    }
}