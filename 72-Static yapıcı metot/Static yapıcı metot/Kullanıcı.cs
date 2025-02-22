using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_yapıcı_metot
{
    public class Kullanıcı
    {
        private int kullanıcıID { get; set; }
        private string isim { get; set; }
        private int yas { get; set; }
        private static int maas { get; set; }

        static Kullanıcı()
        {
            maas = 25000;
        }
        //yapıcı metot
        public Kullanıcı(int kullaniciİD, string isimm, int yass)
        {
            kullanıcıID = kullaniciİD;
            isim = isimm;
            yas = yass;
        }
        public void bilgileriGöster()
        {
            Console.WriteLine("Kullanıcı Bilgiler");
            Console.WriteLine("İD : " + kullanıcıID);
            Console.WriteLine("İsim : " + isim);
            Console.WriteLine("Yaş : " + yas);
            Console.WriteLine("Maaş : " + maas);
        }
        public void zamyap(int zammiktarı)
        {
            Console.WriteLine("Kullanıcıya zam yapılıyor....");
            Console.WriteLine("Şuanki maaş : " + (maas + zammiktarı));
            Console.ReadLine();
        }
    }
}
