using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tributar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad;
            double ing;
            string respuesta = "No puede tributar";

            Console.Write("Ingrese su edad: ");
            edad = Convert.ToInt32(Console.ReadLine());
            Console.Write("Introduzca sus ingresos mensuales: ");
            ing = Convert.ToDouble(Console.ReadLine());

            if (edad > 16 && ing >1000)
            {
                respuesta = "Puede tributar";
            }
            else
            {
                Console.Write(respuesta);
            }
            Console.ReadKey();
        }
    }
}
