// See https://aka.ms/new-console-template for more information
using Classlar;
class Program
{
    static void Main(string[] args)
    {
        Araba araba1 = new Araba(4, "Balistik", "Mavi");
        Console.WriteLine("Füzenin sayısı : " + araba1.füzeSayisi);
        Console.WriteLine("Füzenin rengi : " + araba1.füzeRengi);
        Console.WriteLine("Füzenin modeli : " + araba1.füzeModeli);

        araba1.füzeSayisi = 4;
        araba1.füzeRengi = "Mavi";
        araba1.füzeModeli = "Balistik";

        araba1.füzeFırlatma();
        araba1.motorCalistir();

        Console.WriteLine("Füze sayısı : " + araba1.füzeSayisi);
        Console.WriteLine("Füze rengi : " + araba1.füzeRengi);
        Console.WriteLine("Füze modeli : " + araba1.füzeModeli);
    }
}

