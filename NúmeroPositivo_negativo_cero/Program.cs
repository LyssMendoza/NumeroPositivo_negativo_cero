using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NúmeroPositivo_negativo_cero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un número entero positivo o negativo");

            int numero = int.Parse(Console.ReadLine());

            if (numero > 0)
            {
                Console.WriteLine("El número ingresado es positivo");

            }
            else if (numero > 0)
            {
                Console.WriteLine("El número ingresado es negativo");
            }
            else
            {
                Console.WriteLine("El número es exactamente cero");
            }
        }
    }
}



