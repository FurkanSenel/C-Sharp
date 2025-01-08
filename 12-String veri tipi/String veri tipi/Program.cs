using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string Metinleri tutmak için kullanılan veri tipidir.

            string isim = "furkan";
            string soyisim = "şenel";
            string c = "hoşgeldiniz";
            string d = "2";
            string a = "-5";
            Console.WriteLine(d);
            Console.WriteLine(isim);
            Console.WriteLine(soyisim);
            Console.WriteLine(c);
            Console.WriteLine(a);
            Console.ReadLine();

            string isimSoyisim;
            isimSoyisim = "furkan şenel";
            Console.WriteLine(isimSoyisim);
            Console.ReadLine();

            string isimSoyisim2 = "furkan şenel";
            string buyukkarakter = isimSoyisim2.ToUpper();
            Console.WriteLine(buyukkarakter);
            Console.ReadLine();

            string isimSoyisim3 = "FURKAN ŞENEL";
            string kucukkarakter = isimSoyisim3.ToLower();
            Console.WriteLine(kucukkarakter);
            Console.ReadLine();

            string isimSoyisim4 = "furkan şenel";
            string belirlikısım = isimSoyisim4.Substring(2, 7);
            Console.WriteLine(belirlikısım);
            Console.ReadLine();
        }
    }
}
