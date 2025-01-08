using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kullanıcıdan_değer_alma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("isminizi girin");
            string isim = Console.ReadLine();
            Console.WriteLine("soyisminizi girin");
            string soyisim = Console.ReadLine();
            Console.WriteLine("kişinin adı:"+isim);
            Console.WriteLine("kişinin soyadı:"+soyisim);    
            Console.ReadLine();

            Console.WriteLine("1.sınav notunu giriniz: ");
            int birinci_not = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2.sınav notunuzu giriniz");
            int ikinci_not = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("3.sınav notunu giriniz");
            int ucuncu_not = Convert.ToInt32(Console.ReadLine());
            int sonuc = (birinci_not + ikinci_not + ucuncu_not) / 3;
            Console.WriteLine("1.sınav notu: " + birinci_not);
            Console.WriteLine("2.sınav notu: " + ikinci_not);
            Console.WriteLine("3.sınav notu: " + ucuncu_not);
            Console.WriteLine("not ortalaması: " + sonuc);
            Console.ReadLine();

            Console.WriteLine("1.ülkenin ismini giriniz");
            string ulke_ismi1 = Console.ReadLine();
            Console.WriteLine("2.ülkenin ismini giriniz");
            string ulke_ismi2 = Console.ReadLine();
            Console.WriteLine("3.ülkenin ismini giriniz");
            string ulke_ismi3 = Console.ReadLine();
            Console.WriteLine("1.ülkenin ismi: " + ulke_ismi1);
            Console.WriteLine("2.ülkenin ismi: " + ulke_ismi2);
            Console.WriteLine("3.ülkenin ismi: " + ulke_ismi3);
            Console.ReadLine();

            Console.WriteLine("yapılmak istenen 1.icat");
            string birinci_icat = Console.ReadLine();
            Console.WriteLine("yapılmak istenen 2.icat");
            string ikinci_icat = Console.ReadLine();
            Console.WriteLine("yapılmak istenen 3.icat");
            string ucuncu_icat = Console.ReadLine();
            Console.WriteLine("yapılan 1.icat: " + birinci_icat);
            Console.WriteLine("yapılan 3.icat: " + ikinci_icat);
            Console.WriteLine("yapılan 3.icat: " + ucuncu_icat);
            Console.ReadLine();

            Console.WriteLine("merhaba");
            Console.WriteLine("yaşınız nedir ?");
            string yas = Console.ReadLine();

            Console.WriteLine("mesleğiniz nedir ?");
            string meslek = Console.ReadLine();

            Console.WriteLine("yaşadığınız şehir neresidir ?");
            string sehir = Console.ReadLine();

            Console.Clear();

            Console.WriteLine("isim : "+ yas);
            Console.WriteLine("meslek : " + meslek);
            Console.WriteLine("şehir : "+sehir);
            Console.ReadLine();



































        }
    }
}
