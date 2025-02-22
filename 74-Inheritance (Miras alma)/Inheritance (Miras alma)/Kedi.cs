using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance__Miras_alma_
{
    public class Kedi : Hayvan
    {
        //C# ta miras almada : kullanılır. Kedi sınıfı hayvan sınıfından miras alacak.
        //Bir sınıf diğer sınıfın metotlarına, propertylerine sahip olmak istiyorsa iki nokta üst üste
        //konularak onu miras alır.
        //Bir class sadece bir classı miras alabilir.
        //mirası alan classa eklemeler yapılabilir.

        public string kedinin_göz_rengi;
        public void kedi()
        {
            Console.WriteLine("Kedinin göz rengi : " + kedinin_göz_rengi);
            Console.WriteLine("Kedilerin sayım işlemi yapılıyor..");
        }
    }
}
