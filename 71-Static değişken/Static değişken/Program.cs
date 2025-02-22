namespace Static_değişken
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Çalışan c1 = new Çalışan();

            c1.calısanID = 1;
            c1.isim = "furkan";
            c1.yas = 22;
            Çalışan.maas = 20000;

            Console.WriteLine("Çalışan ID : " + c1.calısanID);
            Console.WriteLine("Çalışan isim : " + c1.isim);
            Console.WriteLine("Çalışan yaş : " + c1.yas);
            Console.WriteLine("Çalışan maaş : " + Çalışan.maas);
            Console.ReadLine();
        }
    }
}
