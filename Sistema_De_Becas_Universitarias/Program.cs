using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_De_Becas_Universitarias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota;
            string nivel;

            Console.Write("Ingrese su nota promedio: ");
            nota = Convert.ToDouble(Console.ReadLine());

            Console.Write("\nIngrese su nivel económico (bajo, medio o alto): ");
            nivel = Console.ReadLine().ToLower();

            if (nota >= 17 && nivel == "bajo")
            {
                Console.WriteLine("\nFelicitaciones, usted recibe una beca completa.");
            }
            else if (nota >= 15 && nivel == "medio")
            {
                Console.WriteLine("Usted recibe media beca.");
            }
            else if (nota >= 13 && nivel == "alto")
            {
                Console.WriteLine("Usted recibe 10% de descuento.");
            }
            else
            {
                Console.WriteLine("No obtiene ningún beneficio.");
            }
        }
    }
}
