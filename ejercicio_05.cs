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
            int sumaNotas = 0;
            int cantidadNotas = 0;
            int nota;
            string respuesta;

            while (true)
            {
                Console.Write("Ingrese una nota (o 'fin' para terminar): ");
                respuesta = Console.ReadLine();

                if (respuesta.ToLower() == "fin")
                {
                    break;
                }
                if (int.TryParse(respuesta, out nota))
                {
                    sumaNotas += nota;
                    cantidadNotas++;
                }
                else
                {
                    Console.WriteLine("Entrada invalida. Por favor, ingresa un numero valido o 'fin'.");
                }
            }
            if (cantidadNotas > 0)
            {
                double promedio = (double)sumaNotas / cantidadNotas; 
                Console.WriteLine($"El promedio de las {cantidadNotas} notas es: {promedio:F2}");

                if (promedio >= 6)
                {
                    Console.WriteLine("¡Felicidades! El alumno aprobo la materia.");
                }
                else
                {
                    Console.WriteLine("El alumno no aprobo la materia.");
                }
            }
            else
            {
                Console.WriteLine("No se ingresaron notas para calcular el promedio.");
            }
            Console.ReadKey();
        }
    }
}
