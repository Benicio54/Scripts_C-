using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication29
{
    class Program
    {
        static void Main(string[] args)
        {
            int ciclos = 0; 
            while (ciclos < 3)
            {
                ciclos++; 
                Console.WriteLine("Ingrese 3 numeros decimales:");
                float numeros = float.Parse(Console.ReadLine()); 
                Console.WriteLine("El valor del numero " + ciclos + " es " + numeros); 
            }
            Console.ReadKey();
        }
    }
}
