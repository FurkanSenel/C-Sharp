using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatörlerle_proje_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Kullanıcıdan alınan 3 farklı sınav notunun ortalaması 45 değerine eşit veya büyük mü
             *kontrol etme
             */
            Console.Write("Not 1 değeri : ");
            string not1 = Console.ReadLine();
            Console.Write("Not 2 değeri : ");
            string not2 = Console.ReadLine();
            Console.Write("Not 3 değeri : ");
            string not3 = Console.ReadLine();
            Console.WriteLine("Değerleriniz alındı hesaplama işlemi yapılıyor...");
            decimal dnot1 = Convert.ToDecimal(not1);
            decimal dnot2 = Convert.ToDecimal(not2);
            decimal dnot3 = Convert.ToDecimal(not3);
            decimal ortalama = (dnot1 + dnot2 + dnot3) / 3;
            bool kontrol = ortalama >= 45;
            Console.WriteLine("Ortalama değer 45 değerinden büyük veya eşit mi? "+kontrol);
            Console.ReadLine();
        }
    }
}
