using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    class Program
    {
        static void Main(string[] args)
        {
            int b, a, r;
            Console.WriteLine("Ingrese 2 números: ");
            b = int.Parse(Console.ReadLine());
            a = int.Parse(Console.ReadLine());
            r = b * a;
            Console.WriteLine("El área del rectángulo es: " + r);
        }
    }
}
