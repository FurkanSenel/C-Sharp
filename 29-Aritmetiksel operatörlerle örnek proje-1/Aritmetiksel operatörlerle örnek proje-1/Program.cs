using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aritmetiksel_operatörlerle_örnek_proje_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //İsminiz : 
            //Soyisminiz :
            //Doğum Yılınız :
            //Ekranı Temizle
            //.....
            Console.WriteLine("Bilgiler : ");
            Console.Write("İsminiz : ");
            string isim = Console.ReadLine();
            Console.Write("Soyisminiz : ");
            string soyisim = Console.ReadLine();
            Console.Write("Doğum Yılınız : ");
            string dogumyil = Console.ReadLine();
            Console.Clear();
            int yil = Convert.ToInt32(dogumyil);
            int mevcutyil = 2024;
            int yas = mevcutyil - yil;
            string mesaj = "Merhaba "+isim+" "+soyisim+" " + yas + " " + "yaşındasınız...";
            Console.WriteLine(mesaj);
            Console.ReadLine();





        }
    }
}
