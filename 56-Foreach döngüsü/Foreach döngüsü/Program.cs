using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreach_döngüsü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //foreach döngüsü
            //diziler için kullanılan bir döngüdür.
            {
                string[] isimler = { "furkan", "emir", "turgut" };
                foreach (string s in isimler)
                {
                    Console.WriteLine(s);
                }
                Console.ReadLine();
            }
            {
                string[] füze = new[] { "GÖKDOĞAN", "BOZDOĞAN", "RAFAEL", "KEMANKEŞ" };
                foreach (var item in füze)
                {
                    Console.WriteLine(item);
                }
                Console.ReadLine();
            }
            //int dizisi ile foreach döngüsü
            {
                int[] sayi = new int[3];
                sayi[0] = 1;
                sayi[1] = 2;
                sayi[2] = 3;
                foreach (int i in sayi)
                {
                    Console.WriteLine(i);
                }
                Console.ReadLine();
            }
            //double dizisi ile foreach döngüsü
            {
                double[] ondalik = { 2.76, 1.59, 9.54, 0.34, 3.24 };
                foreach (double d in ondalik)
                {
                    Console.WriteLine(d);
                }
                Console.ReadLine();
            }
            //char dizisi ile foreach döngüsü
            {
                char[] karakter = { 'a', 'b', 'c', };
                foreach (char c in karakter)
                {
                    Console.WriteLine(c);
                }
                Console.ReadLine();
            }


        }

    }
}







