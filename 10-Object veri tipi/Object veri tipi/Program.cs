using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Object_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Tüm veri tiplerinin atasıdır.
            //Tüm veri tiplerini tanır.Hiçbir veri tipini ayırt etmez.

            object a = 5;
            object b = "furkan";
            object c = 'b';
            object d = 3.12;
            object e = true;
            object f = -10;
            object g = -698.54;
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(f);
            Console.WriteLine(g);
            Console.ReadLine();



        }
    }
}
