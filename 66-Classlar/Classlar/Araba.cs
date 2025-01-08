using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classlar
{
    public class Araba
    {
        public int füzeSayisi;
        public string füzeModeli;
        public string füzeRengi;

        //yapıcı metot
        public Araba(int _füzeSayisi, string _füzeModeli, string _füzeRengi)
        {
            füzeSayisi = _füzeSayisi;
            füzeModeli = _füzeModeli;
            füzeRengi = _füzeRengi;
        }

        public void motorCalistir()
        {
            Console.WriteLine("Motor çalışıyor...");
        }
        public void füzeFırlatma()
        {
            Console.WriteLine("Füzeler fırlatılıyor...");
        }
    }
}
