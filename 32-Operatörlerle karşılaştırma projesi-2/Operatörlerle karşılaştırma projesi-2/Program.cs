using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatörlerle_karşılaştırma_projesi_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //eşitmi değil mi karşılaştırması
            int s1 = 100;
            int s2 = 150;
            bool kontrol = s1 == s2;
            bool kontrol2 = s1 != s2;
            Console.WriteLine(kontrol);
            Console.WriteLine(kontrol2);
            Console.ReadLine();
        }
    }
}
