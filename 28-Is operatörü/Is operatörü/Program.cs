
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Is_operatörü
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Is operatörü kutulamada değerin hangi tipte tutulduğunu gösterir
            int s1 = 100;
            object o1 = s1;
            Console.WriteLine(o1);
            s1 = (int)o1;
            //s1 = (byte)o1; //object değeri byte veri tipinde tutmuyor
            bool kontrol1 = o1 is int;
            bool kontrol2 = o1 is byte;
            Console.WriteLine(kontrol1);//object değeri int veri tipinde tutuyor
            Console.WriteLine(kontrol2);
            Console.ReadLine();
        }
    }
}
