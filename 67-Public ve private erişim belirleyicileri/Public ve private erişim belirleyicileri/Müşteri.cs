using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Public_ve_private_erişim_belirleyicileri
{
    public class Müşteri
    {
        public string isim;
        public int maasDeger;
        public string cinsiyet;
        private int yas;

        public Müşteri()
        {
            Console.WriteLine("Müşteri sınıfının yapıcı metodu çalıştı.");
        }
        //private ile diğer sınıflara erişilemez.
        //public ile diğer sınıflara erişilebilir.
        public void musteriBilgileriGoster()
        {
            Console.WriteLine("İsmi : " + isim);
            Console.WriteLine("Maaşı : " + maasDeger);
            Console.WriteLine("Cinsiyeti : " + cinsiyet);
            Console.WriteLine("Yaşı : " + yas);
        }
        private void İsimCinsiyetYazdır(string musteriİsim, string musteriCinsiyet)
        {
            Console.WriteLine("Müşterinin isim ve cinsiyeti : " + musteriİsim + " " + musteriCinsiyet);
        }
    }
}
