using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicioparasubiragithub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaramos variables:
            int suma, edad1,edad2;
            //Pedimos los datos:
            Console.WriteLine("Ingresa la edad de Josè: ");
            edad1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingresa la edad de Julia: ");
            edad2 = Convert.ToInt32(Console.ReadLine());
            //Realizamos la suma de las edades de ambos:
            suma = edad1 + edad2;
            Console.WriteLine("La suma de las edades de Josè y Julia es: " + suma);
            Console.ReadKey();
        }
    }
}
