using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication28
{
    class Program
    {
        static void Main(string[] args)
        {
            int ciclos = 0; 
            int contador1 = 0;
            int contador2 = 0;
            int contador3 = 0;

            int n;
            Console.WriteLine("Ingrese la cantidad de números:");
            n = int.Parse(Console.ReadLine()); 

            float numeros;

            while (ciclos < n)
            {
                Console.WriteLine("Ingrese un número:");
                numeros = float.Parse(Console.ReadLine()); 

                ciclos++; 

                if (numeros < 15)
                {
                    contador1++;
                }
                else if (numeros > 50)
                {
                    contador2++;
                }
                else if (numeros >= 25 && numeros <= 45)
                {
                    contador3++;
                }
            }
            Console.WriteLine("Hay " + contador1 + " numeros menores que 15.");
            Console.WriteLine("Hay " + contador2 + " números mayores que 50.");
            Console.WriteLine("Hay " + contador3 + " entre 25 y 45.");
            Console.ReadKey();
        }
    }
}
