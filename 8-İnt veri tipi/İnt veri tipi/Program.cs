using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İnt_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //İnt veri tipi -2.147.483.648 ile 2.147.483.647 arasında değer depolayabilmektedir.
            //Tam sayı tanımlamak için en çok kullanılan veri tipi int'dir.
            //ondalıklı sayı tutmaz sadece tam sayıları tutar.

            int ilkDegisken = 150000;
            Console.WriteLine(ilkDegisken);
            Console.ReadLine();

            int birinciDegisken = 150000;
            int ikinciDegisken = -500000;
            int ucuncudegisken = 250505;
            int dorduncudegisken = 301273;
            Console.WriteLine(birinciDegisken);
            Console.WriteLine(ikinciDegisken);
            Console.WriteLine(ucuncudegisken);
            Console.WriteLine(dorduncudegisken);
            Console.ReadLine();

            //int veri tipinde aritmetik işlemler

            int a = 70469;
            int b = 20395;
            int sonuc = a + b;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            int c = 650394;
            int d = 28310;
            int sonuc2 = c - d;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            int e = 2002;
            int f = 6;
            int sonuc3 = e / f;
            Console.WriteLine(sonuc3);
            Console.ReadLine();
            //int veri tipinde bölme işleminde sonuç yine tam sayı olur. Sonucun tam sayı kısmını verir.

            int h = 7048025;
            int i = 1206381;
            int sonuc4 = h * i;
            Console.WriteLine(sonuc4);
            Console.ReadLine();

            int j = 100;
            int k = 6;
            int sonuc5 = j % k;
            Console.WriteLine(sonuc5);
            Console.ReadLine();

            //int veri tipinde maksimum ve minimum değer alma
            int MaxDeger = int.MaxValue;
            int MinDeger = int.MinValue;
            Console.WriteLine(MaxDeger);
            Console.WriteLine(MinDeger);
            Console.ReadLine();

            //int veri tipinde aritmetik işlem kontrol etme

            int ab = 100;
            int bc = 5;
            bool kontrol = ab / bc == 20;
            Console.WriteLine(kontrol);
            Console.ReadLine();

            int abc = 200;
            int bca = 10;
            bool kontrol2 = abc / bca == 10;
            Console.WriteLine(kontrol2);
            Console.ReadLine();




























        }
    }
}
