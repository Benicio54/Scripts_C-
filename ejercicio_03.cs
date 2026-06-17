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
            int sumaEdades = 0;
            int cantidadCompaneros = 0; 
            int edad;
            string respuesta; 

            while (true) 
            {
                Console.Write("Ingrese la edad del companero (o 'fin' para terminar): "); 
                respuesta = Console.ReadLine(); 
                if (respuesta.ToLower() == "fin")
                {
                    break;
                }
                if (int.TryParse(respuesta, out edad))
                {
                    sumaEdades += edad;
                    cantidadCompaneros++; 
                }
                else
                {
                    Console.WriteLine("Entrada invalida. Por favor, ingresa un numero o 'fin'.");
                }
            }
            if (cantidadCompaneros > 0)
            {
                double promedio = (double)sumaEdades / cantidadCompaneros; 
                Console.WriteLine($"El promedio de las edades de los {cantidadCompaneros} companeros es: {promedio:F2}");
            }
            else
            {
                Console.WriteLine("No se ingresaron edades.");
            }
            Console.ReadKey();
        }
    }
}
