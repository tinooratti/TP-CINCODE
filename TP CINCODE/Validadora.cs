using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_CINCODE
{
    public static class Validadora
    {
        public static int PedirNumeroEntre(int x, int y)
        {
            //valida que el dato ingresado sea numero y se encuentre entre el rango x e y
            int numero = -1;
            do
            {
                if (!int.TryParse(Console.ReadLine(), out int input))
                    Console.WriteLine("\n" + "El dato ingresado no es un número." +
                                        "\nPor favor, ingrese un nuevo número entre " + x + " y " + y + ".");

                else if (input < x || input > y)
                    Console.WriteLine("\n" + "El valor debe encontrarse entre " + x + " y " + y + "." +
                                        "\nPor favor, ingrese un nuevo número.");

                else
                    numero = input;
            } while (numero == -1);
            return numero;
        }        
               
        public static double PedirDoubleConMsje(string mensaje)
        {
            double x;
            bool ok;

            do
            {
                Console.WriteLine(mensaje);

                string entrada = Console.ReadLine();

                entrada = entrada.Replace(".", ",");

                ok = double.TryParse(entrada, out x);

                if (x < 0 || !ok)
                {
                    Console.WriteLine("Ingreso invalido. Por favor ingrese un numero no negativo.");
                    Console.WriteLine();
                    ok = false;
                }
            } while (x < 0 || !ok);
            return x;
        }

        public static int PedirIntEntreConMsje(string mensaje, int x, int y)
        {
            //valida que el dato ingresado sea numero y se encuentre entre el rango x e y
            int numero = -1;
            do
            {
                Console.WriteLine(mensaje);
                if (!int.TryParse(Console.ReadLine(), out int input))
                    Console.WriteLine("El dato ingresado no es un número." +
                                      "\nIntente nuevamente." +
                                      "\n");

                else if (input < x || input > y)
                    Console.WriteLine("El valor debe encontrarse entre " + x + " y " + y + "." +
                                      "\nIntente nuevamente." +
                                      "\n");

                else
                    numero = input;
            } while (numero == -1);
            return numero;
        }

        public static int PedirEnteroConMsje(string mensaje)
        {
            int x;
            bool ok;

            do
            {
                Console.WriteLine(mensaje);
                ok = int.TryParse(Console.ReadLine(), out x);

                if (x < 0 || !ok)
                {
                    Console.WriteLine("Ingreso invalido. Por favor ingrese un numero entero: ");
                    ok = false;
                }
            } while (x < 0 || !ok);
            return x;
        }
    }
}
