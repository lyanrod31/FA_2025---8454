using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA1_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer2();
            Console.ReadKey();
        }

        static void ejer1()
        {
            string nombre, carrera;

            Console.Write("Ingrese su nombre: ");
            nombre= Console.ReadLine();

            Console.Write("Ingrese su carrera: ");
            carrera= Console.ReadLine();

            Console.WriteLine($"{nombre}, BIENVENIDO AL CURSO DE FUNDAMENTO DE ALGORITMO DE LA CARRERA {carrera}");
        }

        static void ejer2()
        {
            string nombre;

            Console.Write("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.WriteLine($"\"{nombre}\"");
        }

        static void ejer3()
        {
            int num1, num2;

            Console.Write("Ingrese el primer numero entero: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Ingrese el segundo numero entero: ");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"La suma es: {num1 + num2}");
            Console.WriteLine($"La resta es: {num1 - num2}");
            Console.WriteLine($"La multiplicacion es: {num1 * num2}");

            if ( num2 != 0 )
            {
                Console.WriteLine($"La division es {num1 / num2}");
            }
            else
            {
                Console.WriteLine("No se puede dividir entre 0.");
            }
        }

        static void ejer4()
        {

        }

        static void ejer5()
        {

        }

        static void ejer6()
        {

        }
    }
}
