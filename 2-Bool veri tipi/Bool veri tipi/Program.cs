using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bool_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool kontrol1 = true;
            bool kontrol2 = false;
            bool sonuc = 10 > 5;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            bool bc = true;
            bool cb = false;
            bool kontrol = 5 > 10;
            Console.WriteLine(kontrol);
            Console.ReadLine();

            //Bool veri tipinde toplama ve çıkarma kontrol etme.
            bool zc = true;
            bool zb = false;
            bool sonuc2 = (100 + 150 == 200);
            Console.WriteLine(sonuc2);
            Console.ReadLine();



        }
    }
}
