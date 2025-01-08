using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatörlerle_karşılaştırma_projesi_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int s1 = 200;
            int s2 = 150;
            //büyük mü küçük mü karşılaştırması
            bool sonuc = s1 < s2;
            bool sonuc2 = s2 < s1;
            Console.WriteLine(sonuc);
            Console.WriteLine(sonuc2);
            Console.ReadLine();
        }
    }
}
