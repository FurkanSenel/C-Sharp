using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Float_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Float veri tipinde değerin sonuna f konulur.
            //f Yoksa double olarak tanımlanır ve hata verir.
            //çıktıda 7 ile 8 basamak arasına kadar ondalıklı sayıları tutabilir.
            //Negatif değerler tutabilir.
            float ondalikli_sayi1 = 356.56f;
            float ondalikli_sayi2 = 14.5f;
            float ondalikli_sayi3 = 99999999999999999999.9899999999999999f;
            float ondalikli_sayi4 = 38.90f;
            float ondalikli_sayi5 = -89303.7609f;
            Console.WriteLine(ondalikli_sayi1);
            Console.WriteLine(ondalikli_sayi2);
            Console.WriteLine(ondalikli_sayi3);
            Console.WriteLine(ondalikli_sayi4);
            Console.WriteLine(ondalikli_sayi5);
            Console.ReadLine();

            //float veri tipinde maksimum ve minimum değerleri bulma
            float MaxDeger = float.MaxValue;
            float MinDeger = float.MinValue;
            Console.WriteLine(MaxDeger);
            Console.WriteLine(MinDeger);
            Console.ReadLine();

            //float veri tipinde aritmetik işlemler
            float ab = 10.6f;
            float ac = 17.4f;
            float sonuc = ab+ac;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            float ad = 15.478f;
            float ae = 27.1045f;
            float sonuc2 = ad-ae;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            float af = -129.67f;
            float bd = 193.046f;
            float sonuc3 = af*bd;
            Console.WriteLine(sonuc3);
            Console.ReadLine();

            float bm = 1004.73f;
            float bz = 10.019f;
            float sonuc4 = bm/bz;
            Console.WriteLine(sonuc4);
            Console.ReadLine();





            


        }
    }
}
