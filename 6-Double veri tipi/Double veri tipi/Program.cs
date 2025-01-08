using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Double_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //15 basamaklı ondalıklı sayıları tutabilir.
            double ondalikli_sayi = 350.7;
            double ondalikli_sayi2 = -250.6;
            double ondalikli_sayi3 = 174.9;
            Console.WriteLine(ondalikli_sayi);
            Console.WriteLine(ondalikli_sayi2);
            Console.WriteLine(ondalikli_sayi3);
            Console.ReadLine();

            //Double veri tipinde değerin sonuna harf koymaya gerek yoktur. 
            //Değerin sonuna f konulursa hata vermez. Ancak değer büyür.

            //double veri tipinde toplama
            double ab = 150986756.7;
            double bc = 1690439.3284;
            double sonuc = ab + bc;
            Console.WriteLine(sonuc);
            Console.ReadLine() ;

            //double veri tipinde çıkarma
            double df = 1934028989.978796;
            double zv = 1353636907.12132;
            double sonuc2 = df - zv;
            Console.WriteLine(sonuc2);
            Console.ReadLine() ;

            //Double veri tipinde aritmetik işlemleri kontrol etme
            double azr = 200;
            double trk = 210;
            bool sonuc3 = azr + trk == 450;
            Console.WriteLine(sonuc3);
            Console.ReadLine();

            bool ytl = true;
            bool yap = false;
            double turkiye = 257;
            double azerbaycan = 230;
            bool bnm = turkiye > azerbaycan;
            Console.WriteLine(bnm);
            Console.ReadLine();

        }
    }
}
