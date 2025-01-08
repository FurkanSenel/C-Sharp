using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Toplama_ve_çıkarma_operatörleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sayi1 = 5;
            int sayi2 = 12;
            int sonuc = sayi1 + sayi2;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            int sayi3 = 10;
            int sayi4 = 15;
            int sayi5 = 5;
            int sonuc1 = sayi3 + sayi4 - sayi5;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            decimal r = 910.789m;
            decimal p = 90.09m;
            decimal t = -438.97m;
            decimal tt = r - p + t;
            Console.WriteLine(tt);
            Console.ReadLine();

            int sayi6 = 100;
            int sayi7 = 200;
            int sonuc2 = sayi6 - sayi7;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            int sayi8 = 100;
            int sayi9 = 27;
            int sonuc3 = sayi8 + sayi9;
            Console.WriteLine(sonuc3);
            Console.ReadLine();

            byte s1 = 10;
            byte s2 = 10;
            var toplamByte = s1 + s2;//byte veri tipiyle toplama yapılınca sonuç int veri tipinde tutulur.
            Console.WriteLine(toplamByte);
            Console.ReadLine();

            byte s3 = 10;
            byte s4 = 5;
            var s5 = s3 - s4;//byte veri tipiyle çıkarma yapılınca da sonuç int veri tipinde bulunur.
            Console.WriteLine(s5);
            Console.ReadLine();

            //string + int
            string metin1 = "245";
            int a = 10;
            string toplam = metin1 + a;
            Console.WriteLine(toplam);
            Console.ReadLine();
            //string veri tipi toplama operatörü alınca aldığı değerleri sadece birleştirir.

            //int + string 
            //int ile string toplanamaz hata verir. İşlem için string int tipine dönüştürülmeli

            //string + string
            {
                string metin2 = "23";
                string b = "10";
                string c = "merhaba";
                string d = metin2 + b + c;
                Console.WriteLine(d);
                Console.ReadLine();
            }











        }
    }
}
