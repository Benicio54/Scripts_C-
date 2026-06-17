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
            int positivos = 0; 
            int negativos = 0;
            int ceros = 0;
            int contador = 0; 
            int numero;

            while (contador < 5)
            {
                Console.WriteLine("Ingrese un numero:");
                numero = int.Parse(Console.ReadLine());
                if (numero > 0)
                {
                    positivos++;
                }
                else if (numero < 0)
                {
                    negativos++;
                }
                else
                {
                    ceros++;
                }
                contador++; 
            }
            Console.WriteLine("\nResultados:");
            Console.WriteLine("Cantidad de numeros positivos: " + positivos);
            Console.WriteLine("Cantidad de numeros negativos: " + negativos);
            Console.WriteLine("Cantidad de ceros: " + ceros);
            Console.ReadKey();
        }
    }
}
