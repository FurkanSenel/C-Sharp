using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tür_dönüşümleri_örnek_proje
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tür dönüşümleri kullanarak kullanıcıdan alınan bilgilerle ekrana
            //isim, soyisim, şehir, meslek, yaş, kilo ve ayak numarası bilgilerini ekrana yazdırma

            Console.WriteLine("İsminizi girin : ");
            string a = Console.ReadLine();
            Console.WriteLine("Soyisminizi girin : ");
            string b = Console.ReadLine();
            Console.WriteLine("Şehri girin : ");
            string c = Console.ReadLine();
            Console.WriteLine("Yaşınızı girin : ");
            int d = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("kilonuzu girin : ");
            int e = int.Parse(Console.ReadLine());
            Console.WriteLine("Ayak numarası : ");
            string f = Console.ReadLine();
            //iki farklı şekilde int veri tipine çevirme
            int g = Convert.ToInt32(f);
            int h = int.Parse(f);

            Console.WriteLine("İSİM : "+a);
            Console.WriteLine("SOYİSİM : "+b);
            Console.WriteLine("ŞEHİR : "+c);
            Console.WriteLine("YAŞ : "+d);
            Console.WriteLine("KİLO : "+e);
            Console.WriteLine("Ayak numarası : "+f);   
            Console.ReadLine();
        }
    }
}