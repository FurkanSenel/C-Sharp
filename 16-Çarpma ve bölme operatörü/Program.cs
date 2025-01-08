using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Çarpma_ve_bölme_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        { 
      
            //çarpma ve bölme operatörleriyle aritmetik işlemler yapılır.

            int sayi1 = 8;
            int sayi2 = 13;
            int sonuc = sayi1 * sayi2;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            int sayi3 = 76;
            int sayi4 = 17;
            int sonuc2 = sayi3 / sayi4;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            int sayi5 = 46;
            int sayi6 = 8;
            Console.WriteLine(sayi5*sayi6);
            Console.ReadLine();

            int sayi7 = 45;
            int sayi8 = 9;
            Console.WriteLine(sayi7/sayi8);
            Console.ReadLine();

            int sayi9 = 10;
            int sayi10 = 110;
            int sayi11 = 12;
            int sonuc3 = sayi9*sayi10;
            int sonuc4 = sayi10/sayi11;
            Console.WriteLine(sonuc3);
            Console.WriteLine(sonuc4);
            Console.ReadLine();

            byte d1 = 10;
            byte d2 = 10;
            var sss = d1 * d2;//byte veri tipiyle çarpma işlemi yapılınca sonuç int veri tipinde tutulur.
            Console.WriteLine(sss);
            Console.ReadLine();

            //double ile çarpma işlemi sonucunu int veri tipinde tutma
            double aa = 29.0959;
            double bb = 392.45;
            int sonucInt = (int)(aa * bb);
            Console.WriteLine(sonucInt);
            Console.ReadLine();
            //sonuç tam sayı ile tutulur.

            //int ile çarpma işlemi sonucunu double veri tipinde tutma
            int saa = 190;
            int ass = 45;
            double sonucD = saa * ass;
            Console.WriteLine(sonucD);
            Console.ReadLine();

            decimal dd = 198.02730m;
            decimal dd2 = 0.38282m;
            decimal dd3 = dd * dd2;
            Console.WriteLine(dd3);
            Console.ReadLine();

            long ll = 2939393;
            long ll2 = -383;
            long ll3 = ll / ll2;
            Console.WriteLine(ll3);
            Console.ReadLine();

            float ff = 29493.393f;
            float ff2 = 93;
            float ff3 = -19.383f;
            float ff4 = -08.109f;
            float ff5 = -5;
            float ff6 = 39929;
            float sonucF = (ff6 * ff3 / ff4) * (ff2 * ff5 / ff);
            Console.WriteLine(sonucF);
            Console.ReadLine();
        }
    }
}
