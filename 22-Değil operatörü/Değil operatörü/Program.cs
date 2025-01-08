using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Değil_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //"!" değil operatörüdür.
            //var olan bir şeyi zıttına çevirir.

            bool a = true;
            Console.WriteLine(!a);
            Console.ReadLine();

            bool b = false;
            Console.WriteLine(!b);
            Console.ReadLine();

            int c = 10;
            int d = 20;
            bool e = c == d;
            Console.WriteLine(!e);
            Console.ReadLine();

            int f = 30;
            int g = 31;
            bool j = f + g == 61;
            Console.WriteLine(!j);
            Console.ReadLine();

            int k = 32;
            int v = 30;
            bool l = k + v == 75;
            Console.WriteLine(!l);
            Console.ReadLine();

















        }
    }
}
