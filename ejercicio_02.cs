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
            int contador = 0;
            int suma = 0; 
            int numero; 

            while (contador < 4)
            {
                Console.WriteLine("Ingrese el numero " + (contador + 1) + " de 4:"); 
                numero = int.Parse(Console.ReadLine()); 
                suma += numero; 
                contador++; 
            }
            Console.WriteLine("La suma total de los 4 numeros es: " + (suma)); 
            Console.ReadKey();
        }
    }
}
