using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karar_yapıları_örnek_proje_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Menü
             * 1- toplama
             * 2- çıkartma
             * 3- çarpma
             * 4- bölme
             * seçiniz :
             * kurallar : 4.seçenek içerisinde bölen 0 olamaz kontrolü yapılacak
             */
            Console.WriteLine("Menü");
            Console.WriteLine("1- Toplama");
            Console.WriteLine("2- Çıkarma");
            Console.WriteLine("3- Çarpma");
            Console.WriteLine("4- Bölme");
            Console.Write("Seçiniz : ");
            string kullaniciSecim = Console.ReadLine();
            Console.Write("Sayı 1 değerini giriniz : ");
            string s1 = Console.ReadLine();
            Console.Write("Sayı 2 değerini giriniz : ");
            string s2 = Console.ReadLine();
            double sayi1 = Convert.ToDouble(s1);
            double sayi2 = Convert.ToDouble(s2);

            if (kullaniciSecim == "1")
            {
                double toplam = sayi1 + sayi2;
                Console.WriteLine("Toplam : "+toplam);
            }
            else if (kullaniciSecim == "2")
            {
                double cikartma = sayi1 - sayi2;
                Console.WriteLine("Çıkartma : "+cikartma);
            }
            else if (kullaniciSecim == "3")
            {
                double carpma = sayi1 * sayi2;
                Console.WriteLine("Çarpma : "+carpma);
            }
            else if (kullaniciSecim == "4")
            {
                if (sayi2 == 0)
                {
                    Console.WriteLine("Bölen değer 0 olamaz...");
                }
                double bolme = sayi1 / sayi2;
                Console.WriteLine("Bölme : "+bolme);
            }
            else
            {
                Console.WriteLine("Seçim dışı değer girişi yapıldı...");
            }
            Console.ReadLine();
        }
    }
}
