using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance__Miras_alma_
{
    public class Hayvan
    {
        public string hayvan_isim;
        public string hayvan_cinsiyet;
        public string hayvan_rengi;
        public int hayvan_yas;

        public void hayvanbilgisigöster()
        {
            Console.WriteLine("Hayvanın ismi : "+hayvan_isim);
            Console.WriteLine("Hayvanın cinsiyeti : "+hayvan_cinsiyet);
            Console.WriteLine("Hayvanın rengi : "+hayvan_rengi);
            Console.WriteLine("Hayvanın yaşı : "+hayvan_yas);
        }
        
    }
}
