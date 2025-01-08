using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace As_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //as operatörü
            string isim = "furkan";
            object objeString = isim;
            string sonucString = objeString as string;//as operatörü objectin değeri hangi veri tipinde tuttuğunda bakılır
            Console.WriteLine(sonucString);//object değeri string ile tutar
            Console.ReadLine();
        }
    }
}
