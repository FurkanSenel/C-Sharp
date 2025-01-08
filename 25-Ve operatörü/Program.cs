using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ve_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ve operatörü "&&" şeklindedir.
            //Verilen tüm koşullar sağlanıyorsa true döner.

            int sayi1 = 5;
            int sayi2 = 5;
            int sayi3 = 10;
            bool kontrolet = sayi1 == sayi2 && sayi1 < sayi3;
            Console.WriteLine(kontrolet);
            Console.ReadLine();

            int sayi4 = 15;
            int sayi5 = 25;
            int sayi6 = 40;
            bool kontrolet2 = sayi4 == sayi5 && sayi5 < sayi6;
            Console.WriteLine(kontrolet2);
            Console.ReadLine();


            decimal sayi7 = 10.99m;
            decimal sayi8 = 10.99m;
            decimal sayi9 = 100;
            bool kontrol3 = sayi7 == sayi8 && sayi8 < sayi9;
            Console.WriteLine(kontrol3);
            Console.ReadLine();

            int sayi10 = 25;
            int sayi11 = 25;
            int sayi12 = 50;
            bool sonuc = sayi10+sayi11==sayi12&&sayi10==sayi11;
            bool sonuc2 = sayi11+sayi12==sayi12&&sayi11==sayi12;
            Console.WriteLine(sonuc);
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            string kullaniciAdi = "admin";
            string sifre = "123";
            bool donenDeger = kullaniciAdi == "admin" && sifre == "123";
            Console.WriteLine(donenDeger);
            Console.ReadLine();





















        }
    }
}
