using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Karar_yapıları_örnek_proje_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*NOT ORTALAMASI ÖRNEĞİ
             * İSİM VE SOYİSİM
             * NOT 1 : ..
             * NOT 2 : ..
             * NOT 3 : ..
             * ORTALAMA 45 DEĞERİNDEN KÜÇÜK İSE : KALDINIZ
             * ORTALAMA 45 DEĞERİNE EŞİT VEYA 70 DEĞERİNDEN KÜÇÜK İSE : ORTA İLE GEÇTİNİZ
             * ORTALAMA 70 DEĞERİNE EŞİT VEYA 90 DEĞERİNDEN KÜÇÜK İSE : İYİ İLE GEÇTİNİZ
             * ORTALAMA 90 İLE 100 ARASINDA İSE (100 DAHİL) : BAŞARILI TEBRİKLER
             * ORTALAMA DEĞERİ 100'DEN BÜYÜK İSE : NOTLARINIZI KONTROL EDİNİZ
             */
            Console.Write("İsim ve Soyisim : ");
            string isimSysm = Console.ReadLine();
            Console.Write("1.NOT : ");
            string not1 = Console.ReadLine();
            Console.Write("2.NOT : ");
            string not2 = Console.ReadLine();
            Console.Write("3.NOT : ");
            string not3 = Console.ReadLine();
            double not33 = Convert.ToDouble(not1);
            double not22 = Convert.ToDouble(not2);
            double not11 = Convert.ToDouble(not3);
            double ortalama = (not33 + not22 + not11) / 3;
            if(ortalama < 45)
            {
                Console.WriteLine("Kaldınız..");
            }
           else if(ortalama >= 45 && ortalama < 70)
            {
                Console.WriteLine("Orta ile geçtiniz..");
            }
            else if(ortalama>=70 && ortalama < 90)
            {
                Console.WriteLine("İyi ile geçtiniz..");
            }
            else if(ortalama>=90 && ortalama <= 100)
            {
                Console.WriteLine("Başarılı tebrikler..");
            }
            else
            {
                Console.WriteLine("Notlarınızı kontrol edin..");
            }
            Console.WriteLine("İsim ve soyisim : " + isimSysm);
            Console.WriteLine("Not ortalaması : " + ortalama);
            Console.ReadLine();
        }
    }
}
