using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Byte_veri_tipi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //0 ile 255 arasındaki değerleri tutar.
            //255'den sonraki değerleri tutmaz. Hata verir.
            //Negatif değerler almaz.
            byte birinci = 5;
            byte ikinci = 25;
            byte ucuncu = 255;
            Console.WriteLine(birinci);
            Console.WriteLine(ikinci);
            Console.WriteLine(ucuncu);
            Console.ReadLine();

            //Byte veri tipinde maksimum ve minimum değerler alma
            byte MaxDeger = byte.MaxValue;
            byte MinDeger = byte.MinValue;
            Console.WriteLine(MaxDeger);
            Console.WriteLine(MinDeger);
            Console.ReadLine();

            //byte veri tipinde toplama
            byte zv = 28;
            byte zn = 94;
            int sonuc = zv + zn;
            Console.WriteLine(sonuc);
            Console.ReadLine();

            //byte veri tipinde çıkarma
            byte rv = 204;
            byte tk = 100;
            int sonuc2 = rv - tk;
            Console.WriteLine(sonuc2);
            Console.ReadLine();

            //byte veri tipinde aritmetik işlem kontrol etme
            bool kontrol = true;
            bool kontrol2 = false;
            byte abc = 50;
            byte bcx = 100;
            bool sonuc3 = abc > bcx;
            Console.WriteLine(sonuc3);
            Console.ReadLine();

            bool zbc = true;
            bool bcz = false;
            byte bbc = 60;
            byte asd = 70;
            bool sonuc4 = bbc + asd == 130;
            Console.WriteLine(sonuc4);
            Console.ReadLine();







        }    
    }
}
